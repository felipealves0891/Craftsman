<!-- spectro-managed: true -->
# Tarefas: Resumo de valores no detalhe do pedido

| ID | Tarefa | Requisito | Critério de aceite | Componentes afetados | Dependências | Conclusão e testes esperados | Risco | Status |
|---|---|---|---|---|---|---|---|---|
| `TASK-001` | Encaminhar o preço unitário dos itens ao modelo de linha consumido pelo componente de detalhe. | `FR-002`, `CON-001`, `CON-002` | `AC-002` | `src/App/Views/Orders/Details.cshtml`; `OrderDetailsPage.OrderItemRow` em `src/App/Components/Orders/OrderDetailsPage.razor`; testes que constroem o record | — | Cada linha recebida pelo componente contém quantidade e preço unitário do item original. Usos e testes afetados atualizados; build e testes direcionados aprovados. | Mudança no record pode deixar construções em testes desatualizadas. | completed |
| `TASK-002` | Substituir o card isolado de desconto pelo bloco de resumo monetário no detalhe do pedido. | `FR-001`, `FR-002`, `FR-003`, `NFR-001`, `CON-001`, `CON-002` | `AC-001`, `AC-002`, `AC-005`, `AC-006` | `src/App/Components/Orders/OrderDetailsPage.razor`; testes de componente em `tests/Craftsman.Tests/Application` | `TASK-001` | Três rótulos, formatação `ToString("C")`, total por soma de quantidade × preço unitário, desconto de `DiscountAmount` e subtração direta implementados. Testes de renderização confirmam remoção do card antigo e preservação do conteúdo relevante. | Divergência de cultura/formatação ou perda acidental de conteúdo ao substituir o bloco. | completed |
| `TASK-003` | Cobrir os limites do resumo para desconto ausente e maior que o total dos itens. | `FR-002`, `CON-002` | `AC-003`, `AC-004` | `tests/Craftsman.Tests/Application/CatalogAndFinanceComponentTests.cs`; `tests/Craftsman.Tests/Integration/Controllers/OrdersAndProductionQueryTests.cs` | `TASK-002` | Testes verificam desconto zero, subtração negativa e resumo exibido pela rota. Suíte completa aprovada (448/448). | Sem risco funcional relevante; assegurar que a formatação represente valores negativos. | completed |

## Regras de execução

- Implementar somente a apresentação e o transporte dos dados necessários no detalhe do pedido; não modificar persistência, contratos externos, cálculo de criação/edição ou liquidação financeira.
- Reutilizar os dados e convenções existentes; não adicionar dependências.
- A ordem é `TASK-001` → `TASK-002` → `TASK-003`; não há ciclos de dependência.
- Executar os gates definidos em `.spectro/config.yaml` durante a implementação, conforme o fluxo do projeto.

## Progresso

- Concluídas: `TASK-001`, `TASK-002`, `TASK-003`
- Bloqueadas: nenhuma

## Verificações

- Build: `dotnet build Craftsman.slnx --no-restore --warnaserror -v minimal` — aprovado, zero avisos e erros.
- Testes direcionados: `CatalogAndFinanceComponentTests` — 22 aprovados.
- Testes completos: `dotnet test Craftsman.slnx --no-restore` fora do sandbox — 448 aprovados, zero falhas.
- Vulnerabilidades de pacotes: `dotnet list Craftsman.slnx package --vulnerable --include-transitive` — nenhum pacote vulnerável identificado nas fontes consultadas.
- Cobertura: não executada. O gate local calcula linhas novas somente de commits em `HEAD` e exige árvore limpa; as mudanças atuais ainda não estão commitadas, então essa medição não incluiria a implementação.
