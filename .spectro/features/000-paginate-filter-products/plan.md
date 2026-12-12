<!-- spectro-managed: true -->
# Plano: Paginação e filtros na lista de produtos

## Contexto e objetivo técnico

- A rota `/Products` é atendida por `ProductsController.Index`, que chama `ProductCatalogAppService.ListProductsAsync` e envia a coleção para `Views/Products/Index.cshtml`.
- A view mapeia os dados para `ProductsIndexPage`, componente Razor configurado com `render-mode="Static"`; portanto, os controles devem funcionar sem interatividade Blazor no cliente.
- `ProductRepository.ListAsync` já ordena por nome, carrega produtos e fichas técnicas e usa o cache existente. A alteração pode filtrar e paginar esse resultado no serviço de aplicação, sem alterar persistência ou domínio.

## Solução proposta

- Transformar a navegação da listagem em uma consulta GET à rota `/Products`, com parâmetros de nome, status, número da página e tamanho da página.
- Adicionar um resultado de página para a listagem, contendo linhas, filtros selecionados, página atual, tamanho selecionado, total filtrado e total de páginas. Manter os view models na camada App.
- No serviço de catálogo, aplicar filtro parcial de nome com `StringComparison.OrdinalIgnoreCase` (case-insensitive e sensível a acentos), filtro opcional por `ProductStatus`, ordenação determinística por nome e identificador, contagem e paginação.
- Aceitar somente os tamanhos 5, 10, 25, 50 e 100. Usar 10 quando o tamanho recebido não for válido ou estiver ausente. Tratar status inválido como Todos para que entradas de URL não gerem falha.
- Preservar a página solicitada quando válida. Se filtros ou tamanho reduzirem o número de páginas, ajustar para a última página disponível; quando não houver resultados, usar página 1 e exibir lista vazia. Normalizar página ausente ou menor que 1 para 1.
- Adicionar formulário GET para nome, status e tamanho na view/componente; os links Anterior e Próxima devem preservar filtros e tamanho. Desabilitar a navegação nos limites e apresentar o estado vazio também quando filtros não retornarem resultados.
- Preservar as ações, colunas, rótulos localizados, autorização de leitura e codificação Razor já existentes.

## Arquitetura e contratos

- `ProductsController.Index`: receber os parâmetros da query string e encaminhá-los ao serviço; retornar o modelo de listagem enriquecido para a view.
- `ProductCatalogAppService`: fornecer filtragem, ordenação, contagem, validação/normalização de parâmetros e cálculo dos limites de página usando `ListProductsAsync`/repositório existente.
- Modelos App: representar consulta e resultado paginado sem expor entidades de persistência ao componente.
- `Views/Products/Index.cshtml` e `Components/Products/ProductsIndexPage.razor`: conectar filtros, estado atual e navegação por GET, mantendo renderização estática.
- Não há gravação de dados, alteração de esquema ou mudança de contrato de domínio. Cancelamento continua sendo propagado ao repositório.

## Alternativas consideradas

- Fazer paginação e filtragem no banco: pode reduzir materialização para catálogos grandes, mas exigiria ampliar o contrato do repositório e tratar tradução/collation da busca. O fluxo atual já carrega a listagem completa com cache e não há requisito de volume que justifique essa camada agora.
- JavaScript ou estado interativo Blazor: desnecessário para filtros aplicados por envio de formulário e adicionaria estado cliente a uma página atualmente estática.

## Riscos e compatibilidade

- O serviço e o repositório materializam a coleção completa, inclusive dados de ficha técnica, antes de paginar. Isso preserva o comportamento e o cache existentes, mas o custo cresce com o catálogo; reavaliar se medições indicarem latência ou memória relevantes.
- `StringComparison.OrdinalIgnoreCase` define comparação independente de cultura, sem remover diacríticos. Cobrir explicitamente caixa e acentos nos testes para evitar divergência acidental.
- Parâmetros de query são entrada não confiável: restringir tamanho a uma allowlist, normalizar números e enum e nunca interpolar esses valores em SQL/HTML. A saída continua codificada pelo Razor.
- Alterações não devem afetar edição, ficha técnica, mapeamentos, políticas de leitura nem navegação para ações de cada produto.

## Estratégia de testes

- Serviço: testar busca parcial sem distinção de caixa e com distinção de acentos, filtro de cada status e Todos, ordenação estável, páginas, contagem, lista vazia, tamanhos permitidos/padrão e ajuste de página após redução dos resultados.
- Controller: verificar parâmetros enviados ao resultado da view e normalização de entrada inválida, sem alterar a política de autorização.
- Componente/view: verificar controles e valores selecionados, preservação dos filtros nos links, limite/estado desabilitado de Anterior e Próxima, tabela e estado vazio.
- Executar a suíte `dotnet test Craftsman.slnx` e os gates definidos na constituição/configuração durante implementação; este plano não executou testes.

## Rastreabilidade

| Requisito | Critério de aceite | Tarefa |
|---|---|---|
| `FR-001` | `AC-001` | `TASK-002`, `TASK-003` |
| `FR-002`, `NFR-001` | `AC-002` | `TASK-002`, `TASK-003`, `TASK-004` |
| `FR-003` | `AC-003` | `TASK-001`, `TASK-004` |
| `FR-004`, `CON-002` | `AC-004` | `TASK-001`, `TASK-003`, `TASK-004` |
| `FR-005` | `AC-005`, `AC-006` | `TASK-001`, `TASK-002`, `TASK-003`, `TASK-004` |
| `CON-001` | Escopo revisado em todas as tarefas | `TASK-001` a `TASK-004` |
