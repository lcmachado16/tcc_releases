#!/usr/bin/env bash
# Roda foremost, scalpel e photorec sobre o mesmo dataset.
#   ./run_experiment.sh              roda o experimento
#   ./run_experiment.sh -getDataset  baixa o dataset e sai
# Saída: ${DATASET_CORPORA}_outputs/{foremost,scalpel,photorec}/
set -Eeuo pipefail

# ==========================================
# Configuração (fixa)
# ==========================================

# DATASET_CORPORA="crefs" 
DATASET_CORPORA="DFTT" 

# DATASET_NAME="L0_Graphic"      
# DATASET_NAME="L1_Graphic"      
# DATASET_NAME="L2_Graphic"      
# DATASET_NAME="L3_Graphic"      
# DATASET_NAME="L4_Graphic"      
# DATASET_NAME="L5_Graphic"     
DATASET_NAME="11-carve-fat" 

DATASET_DIR="datasets" 
DATASET_FILE="${DATASET_DIR}/${DATASET_NAME}.dd"

OUT_DIR="outputs"

EXECUTION_ID="01"                   # id do experimento, pra diferenciar saídas de diferentes execuções
DATASET_URL="https://cfreds-archive.nist.gov/FileCarving/Images/${DATASET_NAME}.dd.bz2"

## -------------------------------------------
FOREMOST_CONFIG_FILE="foremost.conf"
SCALPEL_CONFIG_FILE="scalpel.conf"
## -------------------------------------------

## ==========================================
## Configuração (dinâmica)
OUT_TARGET="${OUT_DIR}/${DATASET_CORPORA}_${DATASET_NAME}_outputs_${EXECUTION_ID}"
## ==========================================

## ============================
## Argumento: -getDataset
## ============================
if [ "${1:-}" = "-getDataset" ] || [ "${1:-}" = "--get-dataset" ]; then
    if [ -f "${DATASET_FILE}" ]; then
        echo "${DATASET_FILE} já existe. Nada a fazer."
        exit 0
    fi
    echo "Baixando ${DATASET_URL}"
    # Baixa para .part e só renomeia no final, para um download interrompido
    # não deixar um ${DATASET_FILE} incompleto.
    trap 'rm -f "${DATASET_FILE}.part"' EXIT
    curl -fsS "${DATASET_URL}" | bzip2 -dc > "${DATASET_FILE}.part"
    #mv "${DATASET_FILE}.part" "${DATASET_FILE}" # melhorar aqui 
    mv "${DATASET_FILE}.part" "${DATASET_FILE}"
    echo "Dataset salvo em ${DATASET_FILE}"
    exit 0
fi

if [ $# -gt 0 ]; then
    echo "Argumento desconhecido: $1"
    echo "Uso: $0 [-getDataset]"
    exit 1
fi

## ===========================
## Print config
## ===========================
 TOTAL=3
step() {    # step <n> <ferramenta>
    SECONDS=0
    echo
    echo "================================="
    echo "  [$1/${TOTAL}] $2"
    echo "================================="
}

## ============================
## Pre Run
## ============================
if [ ! -f "${DATASET_FILE}" ]; then
    echo "Dataset file not found: ${DATASET_FILE}"
    echo "Para baixar, rode: $0 -getDataset"
    exit 1
fi

for conf in "${FOREMOST_CONFIG_FILE}" "${SCALPEL_CONFIG_FILE}"; do
    if [ ! -f "${conf}" ]; then
        echo "Config file not found: ${conf}"
        exit 1
    fi
done

if [ -e "${OUT_TARGET}" ]; then
    echo "${OUT_TARGET} já existe. Apague ou renomeie antes de rodar de novo."
    exit 1
fi

## ============================
## RUN
## ============================
mkdir -p "${OUT_TARGET}/foremost" "${OUT_TARGET}/scalpel" "${OUT_TARGET}/photorec"

step 1 "foremost"
nix-shell -p foremost --run "foremost -c ${FOREMOST_CONFIG_FILE} -i ${DATASET_FILE} -o ${OUT_TARGET}/foremost"

step 2 "scalpel"
nix-shell -p scalpel --run "scalpel -c ${SCALPEL_CONFIG_FILE} -o ${OUT_TARGET}/scalpel ${DATASET_FILE}"

step 3 "photorec"

IMG_ABS="${PWD}/${DATASET_FILE}"
(cd "${OUT_TARGET}/photorec" && nix-shell -p testdisk --run "photorec /d ./ /cmd $(printf '%q' "${IMG_ABS}") search")


echo "================================="
nix shell nixpkgs#cowsay -c cowsay "funcionou"
echo "---------------------------------"
echo "================================="
