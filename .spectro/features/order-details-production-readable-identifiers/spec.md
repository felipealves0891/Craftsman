<!-- spectro-managed: true -->
# Especificação: Identificadores legíveis na produção do detalhe do pedido

## Problema e objetivo

- Problema: na aba `Producao` do detalhe do pedido, as colunas `Tarefa` e `Produto` exibem identificadores GUID completos, dificultando a leitura e o reconhecimento dos registros.
- Objetivo: facilitar a leitura da tabela exibindo somente os oito primeiros caracteres do identificador da tarefa e o nome do produto associado à tarefa, usando o ID do produto quando o nome estiver vazio.

## Escopo

### Incluído

- Alterar a apresentação da coluna `Tarefa` na aba `Producao` para mostrar somente os oito primeiros caracteres do ID da tarefa.
- Alterar a apresentação da coluna `Produto` na aba `Producao` para mostrar o nome do produto correspondente; se o nome estiver vazio, mostrar o ID do produto.
- Preservar as demais colunas, ações e comportamentos da tabela.

### Excluído

- Alterar identificadores persistidos, contratos de domínio ou chaves usadas nas ações da tarefa.
- Alterar a exibição de identificadores em outras telas ou abas.
- Alterar regras de produção, status, quantidade ou associação entre tarefa e produto.

## Requisitos

### Requisitos funcionais

- `FR-001`: A coluna `Tarefa` deve apresentar apenas os oito primeiros caracteres do ID da tarefa.
- `FR-002`: A coluna `Produto` deve apresentar o nome do produto associado à tarefa; se o nome estiver vazio, deve apresentar o ID do produto.
- `FR-003`: A apresentação reduzida do ID deve afetar somente o texto visível; as ações da tarefa devem continuar vinculadas ao ID completo e correto.
- `FR-004`: As outras informações e ações da tabela de produção devem manter seu comportamento atual.

### Requisitos não funcionais

- `NFR-001`: O nome do produto e o ID reduzido devem ser apresentados como texto da interface, sem alterar os dados persistidos.

### Restrições

- `CON-001`: A mudança deve ficar limitada à apresentação da tabela de produção no detalhe do pedido e aos dados necessários para apresentar o nome do produto.
- `CON-002`: O ID completo da tarefa deve continuar disponível para processamento das ações existentes.

## Critérios de aceite

- `AC-001` (`FR-001`): Dada uma tarefa cujo ID tenha ao menos oito caracteres, quando a aba `Producao` for exibida, então a coluna `Tarefa` mostrará exatamente os oito primeiros caracteres desse ID.
- `AC-002` (`FR-002`): Dada uma tarefa associada a um produto com nome não vazio, quando a aba `Producao` for exibida, então a coluna `Produto` mostrará o nome do produto. Dado um produto cujo nome esteja vazio, então a coluna mostrará o ID do produto.
- `AC-003` (`FR-003`): Dada uma tarefa exibida com ID reduzido, quando o usuário executar uma ação disponível para ela, então a ação continuará processando a tarefa identificada pelo ID completo correto.
- `AC-004` (`FR-004`): Dada a tabela de produção, quando a nova apresentação estiver ativa, então quantidade, status e ações continuarão disponíveis e com o comportamento atual.

## Riscos, dependências e perguntas abertas

- Dependência: a tela atualmente recebe `ProductId` em `ProductionTaskRow`; será necessário disponibilizar o nome do produto correspondente para essa apresentação.
- Risco: IDs com menos de oito caracteres não foram contemplados no exemplo; a regra solicitada especifica os oito primeiros caracteres.

Revisão de segurança: parcial
Escopo revisado: `src/App/Views/Orders/Details.cshtml`, `src/App/Components/Orders/OrderDetailsPage.razor`, `ProductionTaskRow` e `ProductionTaskListItemViewModel`.
Verificações executadas: inspeção estática do fluxo de apresentação; nenhum teste, scanner de segredos ou verificação de dependências foi executado nesta etapa de especificação.
Achados: nenhum achado de segurança identificado na mudança de apresentação especificada.
Riscos residuais / limitações: não foi executado comportamento em runtime; o domínio rejeita nomes vazios ao criar ou renomear produtos; a implementação deve tratar o fallback sem alterar essa invariável.





