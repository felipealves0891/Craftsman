<!-- spectro-managed: true -->
# Especificação: Paginação e filtros na lista de produtos

## Problema e objetivo

- Problema: a lista de produtos não oferece controles para limitar os itens exibidos por página nem para localizar produtos por nome ou status.
- Objetivo: permitir que a pessoa usuária navegue pela lista de produtos em páginas e refine os resultados por nome e status.

## Escopo

### Incluído

- Escolha da quantidade de produtos exibidos por página.
- Navegação para a página anterior e para a próxima.
- Filtro de produtos por nome.
- Filtro de produtos por status.

### Excluído

- Alterações no cadastro, edição ou regras de negócio dos produtos.
- Filtros por campos diferentes de nome e status.
- Alterações em outras listagens da aplicação.

## Requisitos

### Requisitos funcionais

- `FR-001`: A lista de produtos deve permitir selecionar 5, 10, 25, 50 ou 100 itens por página, iniciando com 10 itens.
- `FR-002`: A lista deve permitir avançar para a próxima página e retornar à página anterior quando essas páginas existirem.
- `FR-003`: A lista deve permitir filtrar produtos por correspondência parcial do nome, ignorando diferenças entre maiúsculas e minúsculas e considerando acentos.
- `FR-004`: A lista deve permitir filtrar por status Ativo ou Inativo e oferecer a opção de exibir produtos de todos os status.
- `FR-005`: A paginação deve operar sobre os resultados que correspondem aos filtros ativos. Ao alterar filtros ou quantidade por página, deve manter a página atual se ela continuar válida; caso contrário, deve ajustar para a última página válida, ou página inicial quando não houver resultados.

### Requisitos não funcionais

- `NFR-001`: Os controles devem ser apresentados na página de produtos e indicar de forma compreensível quando uma ação de navegação não estiver disponível.

### Restrições

- `CON-001`: A mudança deve ficar restrita à listagem de produtos e aos dados necessários para paginação e filtragem.
- `CON-002`: A filtragem deve respeitar os status de produto já existentes no sistema: Ativo e Inativo.

## Critérios de aceite

- `AC-001` (`FR-001`): Dada a lista de produtos, quando a pessoa usuária acessar a listagem pela primeira vez, então 10 itens por página estarão selecionados; quando selecionar 5, 10, 25, 50 ou 100, a página exibirá no máximo a quantidade escolhida.
- `AC-002` (`FR-002`, `NFR-001`): Dada uma lista com mais de uma página, quando a pessoa usuária avançar ou voltar, então será exibida a página correspondente; na primeira página não será possível voltar e na última não será possível avançar.
- `AC-003` (`FR-003`): Dada a lista de produtos, quando a pessoa usuária informar parte de um nome no filtro, então os resultados incluirão produtos cujo nome contenha esse trecho sem distinguir maiúsculas de minúsculas; diferenças de acentuação continuarão distinguindo os resultados.
- `AC-004` (`FR-004`, `CON-002`): Dada a lista de produtos, quando a pessoa usuária selecionar Ativo ou Inativo, então serão exibidos somente produtos com esse status; quando selecionar todos os status, serão exibidos produtos Ativos e Inativos.
- `AC-005` (`FR-005`): Dada uma lista filtrada com resultados distribuídos em várias páginas, quando a pessoa usuária navegar entre páginas, então todas as páginas conterão somente produtos que correspondem aos filtros ativos.
- `AC-006` (`FR-005`): Dada uma página atual, quando filtros ou quantidade por página forem alterados, então a página atual será preservada se ainda existir; caso contrário, a navegação será ajustada à última página válida, ou à página inicial se não houver resultados.

## Riscos, dependências e perguntas abertas

- Dependência: a listagem precisa disponibilizar o conjunto de produtos e seus nomes e status para compor os resultados.
- Suposições registradas em clarifications.md: usar 10 itens como valor inicial; busca sensível a acentos.
