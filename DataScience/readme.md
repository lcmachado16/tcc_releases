


# R Packages 
- Rmarkdown 
- 

```sh 
    # sudo dnf install libuv-devel
    # sudo dnf install pandoc
    #Rscript -e "install.packages('rmarkdown', repos='https://cloud.r-project.org')"
    Rscript -e "rmarkdown::render('analise.rmd')"  
```

# Relatório de resultados (`resultados.Rmd`)

Lê todas as pastas com `comparisons/*.csv` dentro de `../out` (um dataset por pasta, ex.: `out/L0`, `out/L1`)
e os gabaritos originais em `GroundTruths/` (para o tamanho da imagem). Usa só pacotes já instalados
(dplyr, tidyr, purrr, stringr, ggplot2, scales, knitr, xml2).

```sh
Rscript -e "rmarkdown::render('resultados.Rmd', output_dir = 'output')"
```