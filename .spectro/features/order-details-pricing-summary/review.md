<!-- spectro-managed: true -->
# Revisão: Resumo de valores no detalhe do pedido

**Decisão:** `approved`

**Revisão de código:** `3f99a0b5a67565c4636d4550091b95b780c71553`, comparada com `a5eb275^` (base da feature). Pacote independente em `reviews/review-20261206T184000Z/`.

## Evidências examinadas

- Especificação, esclarecimento `CL-001`, plano, tarefas, constituição, configuração, diff da feature e relatório de gates.
- Rastreabilidade: todos os requisitos/restrições (`FR-001` a `FR-003`, `NFR-001`, `CON-001` e `CON-002`) estão ligados a tarefas; os critérios `AC-001` a `AC-006` têm indicação de validação. `traceability.json` resultou em `complete`.
- O relatório `gates.json` corresponde ao commit revisado e registra build, 448 testes, verificação de vulnerabilidades e cobertura aprovados.
- A cobertura medida foi 90,77% de linhas e 75,15% de branches. O relatório mostrou cobertura de linhas/branches novas como `N/A`, pois não houve linhas C# modificadas instrumentadas; os testes de renderização e a rota de detalhe exercitam o comportamento novo.

## Requisitos verificados

| Critério | Evidência |
|---|---|
| `AC-001` | O componente substitui o card isolado por um bloco de resumo; o teste de componente afirma a ausência do rótulo antigo. |
| `AC-002` | A view encaminha `UnitPrice`; o componente soma `Quantity * UnitPrice`, usa `DiscountAmount` e exibe os três rótulos. Testes de componente e integração verificam valores representativos. |
| `AC-003` | O teste para pedido sem itens/desconto zero verifica desconto monetário zero. |
| `AC-004` | O teste com desconto maior que o total verifica o resultado negativo da subtração direta. |
| `AC-005` | Os três valores usam `ToString("C")`, conforme a convenção existente; testes comparam os valores formatados pela cultura corrente. |
| `AC-006` | O diff limita a alteração de produção ao transporte do preço unitário e ao bloco de resumo; testes mantêm verificações de cliente, alertas, itens e ações relacionadas. |

## Achados

Nenhum achado identificado. Não há lacunas de rastreabilidade nem achados Critical ou High.

## Segurança e riscos residuais

- Revisão de segurança parcial: a mudança é de leitura e apresentação, sem novos endpoints, permissões, persistência, integrações ou dependências. Conferi o diff e o resultado do gate de pacotes; nenhuma vulnerabilidade de pacote foi reportada. Não foi executado scanner independente de segredos.
- A formatação `ToString("C")` segue a cultura corrente da aplicação, conforme especificado; não seleciona moeda por pedido nem altera cálculos financeiros persistidos.
- A cobertura de linhas novas foi `N/A` por ausência de linhas instrumentadas modificadas; testes de componente e integração cobrem os valores e a renderização do resumo.

**Próxima etapa:** aprovação humana final, conforme os estágios de aprovação configurados no workflow Spectro.
