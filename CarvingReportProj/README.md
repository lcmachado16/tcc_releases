# CarvingReports

Processa os resultados do Scalpel, Foremost e PhotoRec sobre uma imagem e os compara com
o gabarito (GroundTruth.xml), gravando o resultado de cada passo em XML e em CSV.

## Uso

Os caminhos ficam no início de `Program.cs`, relativos à pasta de onde o programa é
executado. Depois:

    dotnet run

O código de saída é 0 em sucesso e 1 em falha (arquivo ausente, formato inválido); os
arquivos gravados são listados na saída padrão e os erros vão para a saída de erro.

O processamento é uma composição de passos independentes:

```csharp
var pipeline = new ParseReports()
    .Combine(new ComputeHashes())
    .Combine(new WriteXml<CarvedReports>())
    .Combine(new CompareWithGroundTruth())
    .Combine(new WriteXml<Comparisons>())
    .Combine(new CalculateMetrics())
    .Combine(new WriteCsv<MetricsReport>());

var inputs = new CarvingInputs(GroundTruthPath)
    .AddTool("scalpel", ScalpelOutput)
    .AddTool("foremost", ForemostOutput)
    .AddTool("photorec", PhotoRecOutput);

pipeline.Run(inputs, new PipelineContext(OutputDirectory));
```

- Cada passo implementa `IStep<TIn, TOut>`: recebe um valor e devolve outro.
- `Combine` junta dois passos em um e só compila se a saída do primeiro for a entrada do
  segundo. Nada executa na composição; a cadeia roda no `Run`.
- A cadeia não guarda dados: a mesma `pipeline` pode rodar várias vezes, com `inputs` e
  pasta de saída diferentes (um dataset por vez).
- `AddTool` aceita o relatório nativo (`audit.txt`, `report.xml`) ou a pasta que o contém.
- `WriteXml<T>` e `WriteCsv<T>` são passos `IStep<T, T>`: gravam o valor que está
  passando e o devolvem inalterado. Entram em qualquer ponto da cadeia, ou em nenhum.

| Passo                    | Entrada         | Saída           |
|--------------------------|-----------------|-----------------|
| `ParseReports`           | `CarvingInputs` | `CarvedReports` |
| `ComputeHashes`          | `CarvedReports` | `CarvedReports` |
| `CompareWithGroundTruth` | `CarvedReports` | `Comparisons`   |
| `CalculateMetrics`       | `Comparisons`   | `MetricsReport` |
| `WriteXml<T>`, `WriteCsv<T>` | `T`         | `T`             |

## Arquivos gerados

| Resultado       | Arquivos na pasta de saída (`.xml` e/ou `.csv`)          | Raiz do XML         |
|-----------------|----------------------------------------------------------|---------------------|
| `CarvedReports` | `reports/<ferramenta>` e `reports/groundtruth`           | `carving_report`    |
| `Comparisons`   | `comparisons/<ferramenta>`                               | `comparison_report` |
| `MetricsReport` | `metrics`                                                | `metrics_report`    |

O layout é fixo (definido em `OutputLayout`), então muda só a pasta raiz de um dataset
para outro.

Há um exemplo de cada um na pasta `exemplos/`. Offsets e tamanhos são sempre em bytes.
Quando um valor não é conhecido ou não pode ser calculado, o elemento é omitido no XML
e o campo fica vazio no CSV.

O XML é o registro de cada passo (com versão do formato e critério de casamento); o CSV
traz os mesmos dados em tabela, para análise:

| CSV                         | Uma linha por        | Colunas                                                                                          |
|-----------------------------|----------------------|--------------------------------------------------------------------------------------------------|
| `reports/<ferramenta>.csv`  | arquivo recuperado   | `tool`, `image_filename`, `filename`, `start_offset`, `length`, `md5`                            |
| `comparisons/<ferramenta>.csv` | resultado (TP/FP/FN) | `tool`, `image_filename`, `detection`, `quality`, `content`, `ground_truth_*`, `carved_*` (cada grupo com `filename`, `start_offset`, `length`, `md5`) |
| `metrics.csv`               | ferramenta           | `image_filename`, `tool` e as métricas, com os mesmos nomes dos elementos do XML                 |

Os códigos (`TP`, `over_carved`...) e os números são idênticos nos dois formatos.

### carving_report

    <carving_report format_version="1.0">
      <tool>Scalpel</tool>
      <image_filename>L0_Graphic.dd</image_filename>
      <carved_files count="4">
        <carved_file>
          <filename>00000002.png</filename>
          <start_offset>5120000</start_offset>
          <length>12966639</length>
        </carved_file>
      </carved_files>
    </carving_report>

| Ferramenta  | start_offset                    | length                                 |
|-------------|---------------------------------|----------------------------------------|
| Scalpel     | coluna Start                    | coluna Length                          |
| Foremost    | coluna File Offset              | tamanho do arquivo recuperado em disco |
| PhotoRec    | img_offset do primeiro byte_run | filesize                               |
| GroundTruth | Start_Sector * sector_size      | File_Size                              |

O audit.txt do Foremost só traz o tamanho arredondado ("130 KB"), então o tamanho exato
é lido do arquivo recuperado, procurado a partir da pasta do audit.txt. Sem os arquivos
recuperados, `length` é omitido.

O gabarito pode trazer um elemento `<MD5>` por entrada (como no DFTT #11); ele vira o
`hash` do arquivo. Elementos que o modelo não usa (`Note`, `End_Sector`, `description`,
`source`) são ignorados. O `<image><filename>` precisa ser o nome do arquivo de imagem
que as ferramentas leram (ex.: `11-carve-fat.dd`), porque é por ele que o pipeline
confere se relatório e gabarito são da mesma imagem.

### Hash dos arquivos recuperados

O passo `ComputeHashes` calcula o MD5 de cada arquivo recuperado, procurando-o pelo nome
a partir da pasta do relatório nativo (as ferramentas gravam em subpastas: `jpg/`,
`jpg-0-0/`, `recup_dir.1/`). Arquivo não encontrado fica sem hash. O gabarito não é
tocado: seu hash vem do XML.

### comparison_report

    <result detection="TP" quality="over_carved" content="different">
      <ground_truth> filename, start_offset, length, hash </ground_truth>
      <carved> filename, start_offset, length, hash </carved>
    </result>

Critério de casamento: `start_offset`.

| detection | Significado                                                              |
|-----------|--------------------------------------------------------------------------|
| `TP`      | o arquivo recuperado começa onde começa um arquivo do gabarito           |
| `FP`      | o arquivo recuperado não começa em nenhum início de arquivo do gabarito  |
| `FN`      | arquivo do gabarito sem nenhum arquivo recuperado no seu início          |

| quality (só em TP) | Significado                                             |
|--------------------|---------------------------------------------------------|
| `exact`            | mesmo tamanho do original                               |
| `over_carved`      | maior que o original (arquivo inteiro + dados a mais)   |
| `truncated`        | menor que o original                                    |
| `unknown`          | tamanho do arquivo recuperado não conhecido             |

`quality` compara apenas os tamanhos: `exact` significa mesmo início e mesmo tamanho.
O conteúdo é verificado à parte, por `content`, quando os dois hashes são conhecidos:

| content (só em TP) | Significado                                           |
|--------------------|-------------------------------------------------------|
| `identical`        | MD5 do recuperado igual ao do gabarito                |
| `different`        | MD5 diferente: ao menos um byte difere                |
| ausente            | gabarito sem MD5 ou arquivo recuperado não encontrado |

Um `exact` com `different` é um arquivo do tamanho certo com conteúdo errado (ex.: o
`haxor2.jpg` do DFTT #11, com um byte de cabeçalho corrompido, se a ferramenta o
recuperar).

Se dois arquivos recuperados começam no mesmo offset, o primeiro do relatório é o TP e os
demais são FP.

Limite: o critério vale para arquivos contíguos (imagens L0). Para imagens com
fragmentação será preciso guardar e comparar os trechos (byte runs) de cada arquivo.

### metrics_report

Por ferramenta, com o conjunto padrão (`MetricSets.Default`, nesta ordem):

| Elemento                                              | Cálculo                                                    |
|-------------------------------------------------------|------------------------------------------------------------|
| `true_positives`, `false_positives`, `false_negatives`| contagens do comparison_report                             |
| `precision`                                           | TP / (TP + FP)                                             |
| `recall`                                              | TP / (TP + FN)                                             |
| `f1`                                                  | 2·TP / (2·TP + FP + FN)                                    |
| `exact`, `over_carved`, `truncated`, `unknown_quality`| contagem de TP por qualidade                               |
| `identical`, `different`, `unverified`                | contagem de TP por verificação de conteúdo                 |
| `strict_precision`                                    | identical / (TP + FP)                                      |
| `strict_recall`                                       | identical / (TP + FN)                                      |
| `strict_f1`                                           | 2·identical / (2·identical + (TP − identical) + FP + FN)   |

Nas métricas estritas só conta como acerto o arquivo byte a byte igual ao original; um TP
com conteúdo diferente ou não verificado conta como erro. Elas ficam omitidas quando
nenhum TP pôde ser verificado (gabarito sem MD5).

Não há métricas em bytes: elas dependem de validar o conteúdo dos arquivos, o que este
pipeline ainda não faz.

## Organização do código

- `Models/`: os dados que passam pela cadeia. `CarvedReports`, `Comparisons` e
  `MetricsReport` implementam `IWritable` (sabem se gravar em XML e CSV).
- `Parsers/`: um `ICarvingParser` por ferramenta; `CarvingParsers` é o registro.
- `Analysis/`: `ReportComparer` (regra de casamento); `Metric` e `MetricSets` (nome e
  fórmula de cada métrica, juntos); `Counts` (contagens de uma comparação, calculadas uma
  vez); `MetricsCalculator` (aplica um conjunto de métricas).
- `Writers/`: o formato de cada XML e CSV; `OutputFormat` guarda a formatação de números
  e os códigos comuns aos dois (`TP`, `over_carved`...), e `OutputLayout` os caminhos.
- `Pipeline/`: `IStep`, `Combine`, `PipelineContext` e `CarvingInputs`.
- `Pipeline/Steps/`: um arquivo por passo.
