NAME    := TCC_Carving
# Versão a partir da tag do Git (v0.0.0.1 -> 0.0.0.1)
VERSION := $(patsubst v%,%,$(shell git describe --tags --always --dirty 2>/dev/null || echo 0.0.0))
PREFIX  := $(NAME)-$(VERSION)
TARBALL := $(PREFIX).tar.gz

# Só arquivos rastreados pelo Git (commitados ou na staging area
# - $(wildcard ...) descarta arquivos rastreados que foram apagados da pasta
# - $(filter-out ...) evita que um tarball antigo entre no novo
FILES := $(filter-out %.tar.gz,$(wildcard $(shell git ls-files --cached)))


all: $(TARBALL)

## =========================
## Empacotamento
## =========================

$(TARBALL): $(FILES)
	tar -czf $@ --transform 's,^,$(PREFIX)/,' $(FILES)

# Cria a tag da versão. Uso: make tag V=0.0.0.1
# Exige árvore limpa e a linha "versao X - ..." no CHANGELOG
tag:
	@test -n "$(V)" || { echo "Uso: make tag V=0.0.0.1"; exit 1; }
	@test -z "$$(git status --porcelain | grep -v '\.tar\.gz$$')" || { echo "Erro: há alterações não commitadas."; exit 1; }
	@grep -qF 'versao $(V) -' CHANGELOG || { echo "Erro: CHANGELOG não tem a entrada \"versao $(V) - ...\"."; exit 1; }
	git tag -a v$(V) -m "Release $(V)"
	@echo "Tag v$(V) criada. Agora rode: make release"

# Release limpo (só o que está no Git), a partir de um commit com tag
release:
	@test -z "$$(git status --porcelain | grep -v '\.tar\.gz$$')" || { echo "Erro: há alterações não commitadas."; exit 1; }
	@git describe --tags --exact-match HEAD >/dev/null 2>&1 || { echo "Erro: HEAD não tem tag. Rode antes: make tag V=x.y.z.w"; exit 1; }
	@grep -qF 'versao $(VERSION) -' CHANGELOG || { echo "Erro: CHANGELOG não tem a entrada \"versao $(VERSION) - ...\"."; exit 1; }
	git archive --format=tar.gz --prefix=$(PREFIX)/ -o $(TARBALL) HEAD
	@echo "Release gerada: $(TARBALL)"

clean:
	rm -f $(NAME)-*.tar.gz

list:
	@printf '%s\n' $(FILES)

## =========================
## dotnet
## =========================

dotnet: dotnet_build
	dotnet run --no-build --project CarvingReportProj/CarvingReports.csproj

dotnet_build:
	dotnet build


.PHONY: all tag release clean list dotnet dotnet_build
.DELETE_ON_ERROR: