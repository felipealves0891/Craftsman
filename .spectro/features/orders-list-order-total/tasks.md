<!-- spectro-managed: true -->
# Tarefas: Valor total na lista de pedidos

| ID | Tarefa | Requisito | Critério de aceite | Componentes afetados | Dependências | Conclusão e testes esperados | Risco | Status |
|---|---|---|---|---|---|---|---|---|
| `TASK-001` | Expor o total líquido calculado no modelo de listagem de pedidos. | `FR-002`, `CON-001`, `CON-002` | `AC-002`, `AC-004` | `src/App/Services/OrderQueryService.cs`; `src/App/Models/OrderListItemViewModel.cs`; `tests/Craftsman.Tests/Shipping/ShippingAppServiceTests.cs` | — | Teste direcionado verifica pedido com múltiplos itens e desconto (65) e pedido sem desconto (36); modelo de listagem atualizado. | Alteração do contrato interno pode deixar consumidores ou construtores de teste desatualizados. | completed |
| `TASK-002` | Substituir a coluna de desconto pela coluna formatada `Valor total do pedido` na tabela geral. | `FR-001`, `FR-002`, `NFR-001`, `CON-001`, `CON-002` | `AC-001`, `AC-002`, `AC-003` | `src/App/Views/Orders/Index.cshtml`; `src/App/Components/Orders/OrdersIndexPage.razor`; `tests/Craftsman.Tests/Application/CatalogAndFinanceComponentTests.cs` | `TASK-001` | Renderização verifica o novo cabeçalho e valor monetário, ausência do cabeçalho antigo e preservação do conteúdo existente. Testes direcionados aprovados (31). | Mudança na linha/tabela pode afetar contagem de colunas e a apresentação; assegurar que as ações e estado vazio permaneçam consistentes. | completed |

## Regras de execução

- Implementar somente o cálculo derivado para listagem e a apresentação da coluna; não alterar persistência, regras de criação/edição, domínio ou liquidação.
- Calcular total líquido por soma dos itens menos desconto monetário registrado, com desconto zero quando ausente e sem limitar resultado negativo.
- Reutilizar a formatação monetária e padrões já existentes; não adicionar dependências nem conversão cambial.
- Ordem: `TASK-001` → `TASK-002`; não há dependências cíclicas.
- A etapa de plano exige aprovação humana conforme `.spectro/config.yaml`; gates são da implementação, não foram executados neste planejamento.

## Progresso

- Concluídas: `TASK-001`, `TASK-002`
- Bloqueadas: nenhuma

## Verificações

- Testes direcionados (`ShippingAppServiceTests` e `CatalogAndFinanceComponentTests`): 31 aprovados.
- Suíte completa (`dotnet test --no-restore --no-build`, fora do sandbox): 449 aprovados.
- Build (`dotnet build --no-restore --warnaserror -v minimal`): aprovado, zero avisos/erros.
- Vulnerabilidades (`dotnet list package --vulnerable`): nenhum pacote vulnerável identificado nas fontes consultadas.
- Cobertura configurada: a primeira execução do runner foi registrada como falha porque a árvore continha alterações tracked não commitadas. A execução adicional com `-AllowDirtyTree` mediu linhas em 90,77% e branches em 75,15% (acima dos limites globais); linhas/branches novas ficaram `N/A` porque o cálculo baseado em `HEAD` não identificou linhas instrumentadas modificadas. O relatório inicial será substituído pela execução pós-commit solicitada.
- Revisão de segurança: fluxo de listagem somente leitura; nenhuma entrada, permissão, persistência, dependência ou log foi alterado. Revisão manual sem achados identificados; o gate de vulnerabilidades não apontou pacotes vulneráveis. Nenhum scanner dedicado de segredos foi executado.
