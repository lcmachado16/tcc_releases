# TCC_Carving

Geração de relatórios de avaliação de ferramentas de *file carving* (Foremost, Scalpel e PhotoRec), comparando os arquivos recuperados por cada ferramenta com o *ground truth* de cada dataset.

## Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download)
- `make`, `git` e `tar` (opcionais, usados pelos alvos do Makefile)

## Presunções (Assumptions)

O programa espera uma pasta chamada `experimento` na raiz do projeto, com esta estrutura:

```
experimento/
├── GroundTruths/
│   ├── datasets.xml                     # índice dos datasets
│   ├── <Dataset>_GroundTruth.xml        # um arquivo por dataset
│   └── ...
└── outputs/
    └── <Dataset>_outputs_<N>/           # uma pasta por execução
        ├── foremost/
        │   ├── audit.txt
        │   └── <tipo>/                  # ex.: jpg/, gif/
        │       └── <arquivo>.<tipo>
        ├── scalpel/
        │   ├── audit.txt
        │   └── <tipo>-<n>-<m>/          # ex.: jpg-2-0/, gif-5-0/
        │       └── <arquivo>.<tipo>
        └── photorec/
            └── recup_dir.<k>/           # tipos misturados na mesma pasta
                └── f<offset>.<tipo>
```

### Exemplo

```
experimento
├── GroundTruths
│   ├── datasets.xml
│   ├── L1_Dataset_GroundTruth.xml
│   ├── L2_Dataset_GroundTruth.xml
│   └── ...
└── outputs
    └── Dataset_Foo_outputs_N
        ├── foremost
        │   ├── audit.txt
        │   ├── gif
        │   │   └── 00126243.gif
        │   └── jpg
        │       └── ...
        ├── photorec
        │   └── recup_dir.1
        │       ├── f0010000.png
        │       └── f0045326.pcx
        └── scalpel
            ├── audit.txt
            ├── gif-5-0
            │   └── 00000080.gif
            └── jpg-2-0
                └── 00000000.jpg
```

### Particularidades de cada ferramenta

| Ferramenta | `audit.txt` | Organização dos arquivos recuperados |
|------------|-------------|--------------------------------------|
| Foremost   | Sim         | Uma pasta por tipo (`jpg/`, `gif/`, ...) |
| Scalpel    | Sim         | Uma pasta por regra de carving (`<tipo>-<n>-<m>/`) |
| PhotoRec   | Não         | Pastas `recup_dir.<k>/` com tipos misturados |

## Como executar

```bash
make dotnet
```

Ou, diretamente com o .NET:

```bash
dotnet build
dotnet run --project CarvingReportProj/CarvingReports.csproj
```

## Análise dos resultados (em desenvolvimento)

A pasta `DataScience/` tem uma análise exploratória em R Markdown (`analise.rmd`). Ela lê os CSVs de comparação gerados pelo programa (`comparisons/*.csv`, dentro de `out/`) e produz tabelas e gráficos de verdadeiros e falsos positivos por ferramenta e por tipo de arquivo.

> **Aviso:** o `analise.rmd` ainda é um rascunho. Ele tem trechos repetidos e experimentais, nomes de variáveis inconsistentes e caminhos fixos (`../out`). Ele será organizado e revisado nas próximas versões. Por enquanto, não o trate como resultado final.

### Requisitos

- R com os pacotes `rmarkdown`, `dplyr` e `ggplot2`
- [Pandoc](https://pandoc.org/)

No Fedora, por exemplo:

```bash
sudo dnf install pandoc libuv-devel
Rscript -e "install.packages(c('rmarkdown', 'dplyr', 'ggplot2'), repos = 'https://cloud.r-project.org')"
```

### Como gerar o relatório

Execute o programa antes, para gerar os CSVs em `out/`, e depois:

```bash
cd DataScience
Rscript -e "rmarkdown::render('analise.rmd')"
```

## Empacotamento

| Comando        | O que faz |
|----------------|-----------|
| `make`         | Gera `TCC_Carving-<versão>.tar.gz` com o estado atual da pasta (inclui arquivos não commitados, respeitando o `.gitignore`) |
| `make release` | Gera o tarball só com o que está commitado no `HEAD` |
| `make list`    | Lista os arquivos que entrariam no tarball |
| `make clean`   | Remove o tarball |

A versão vem de `git describe --tags --always --dirty`.