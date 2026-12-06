<!-- spectro-managed: true -->
# Revisão: Valor total na lista de pedidos

## Resumo

- Decisão: `approved`.
- Revisão realizada contra a especificação, esclarecimento, plano, tarefas, diff, testes e evidências Spectro.
- Não foram identificados achados críticos, altos ou bloqueios de rastreabilidade.

## Revisão e evidências

- Pacote independente: `reviews/review-orders-list-order-total-01/`.
- Traceabilidade automatizada: `complete`; todos os requisitos (`FR-001`, `FR-002`, `NFR-001`, `CON-001`, `CON-002`) e critérios (`AC-001` a `AC-004`) estão associados a tarefas e validações.
- Revisão de revisão/código: o relatório de gates registra a revisão de código `3bbfbbe`; `HEAD` é `4429fc8`, um commit posterior apenas dos artefatos de resultado. A comparação de `src` e `tests` entre essas revisões não mostrou diferenças.
- Gates obrigatórios: build, testes, segurança de pacotes e cobertura passaram no relatório `gates.json`. Evidências registram 449 testes aprovados, nenhum pacote vulnerável identificado, cobertura global de 90,77% de linhas e 75,15% de branches, 100% de linhas novas; cobertura de branches novos `N/A` por não haver branches novos instrumentados.
- Diff revisado: serviço/modelo de listagem, view e componente da tabela, mais testes de serviço e renderização. Nenhuma persistência, contrato externo ou regra financeira além da composição de apresentação foi alterada.

## Requisitos verificados

- `AC-001`: o cabeçalho e a célula da coluna foram substituídos por `Valor total do pedido`; o teste de renderização confirma o novo rótulo e ausência do antigo.
- `AC-002` e `AC-004`: `OrderQueryService.ListAsync` soma quantidade × preço unitário e subtrai o desconto, usando zero quando ausente; teste de serviço cobre pedido com múltiplos itens e pedido sem desconto. O valor é apresentado com `ToString("C")`.
- `AC-003`: a alteração fica no fluxo da listagem e mantém cliente, ações e demais colunas; o teste de renderização confirma conteúdo de pedido e link de detalhes.
- `CON-001` e `CON-002`: não houve alteração em persistência, criação/edição ou liquidação financeira.

## Achados

Nenhum achado de implementação identificado.

## Riscos residuais e limitações

- `tasks.md` ainda contém a observação histórica de que o relatório pré-commit seria substituído. O relatório atual em `gates.json` já registra a execução pós-commit aprovada; essa defasagem textual não afeta o comportamento nem a validade do relatório.
- A formatação continua dependente da cultura corrente por usar `ToString("C")`, seguindo a convenção existente. Não foi introduzida conversão de moeda.
- A revisão de segurança foi manual e o gate de pacotes passou; não houve execução de scanner dedicado de segredos.

## Decisão final

`approved` — sem remediação obrigatória. A implementação atende ao escopo e aos critérios de aceite revisados.
