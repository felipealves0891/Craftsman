<!-- spectro-managed: true -->
# Plano: Resumo de valores no detalhe do pedido

## Contexto e objetivo técnico

A rota de detalhe entrega `OrderDetailViewModel` à view `src/App/Views/Orders/Details.cshtml`. O modelo já contém itens com quantidade, preço unitário e moeda, além do valor monetário do desconto. A view converte os itens para `OrderDetailsPage.OrderItemRow`, mas atualmente não encaminha o preço unitário. O componente `src/App/Components/Orders/OrderDetailsPage.razor` apresenta o desconto isoladamente e usa formatação monetária com `ToString("C")`.

O objetivo técnico é usar os dados já consultados para compor e exibir o resumo solicitado na tela, mantendo o escopo na apresentação e sem modificar a persistência ou o fluxo financeiro.

## Solução proposta

- Estender o modelo de linha usado por `OrderDetailsPage` para carregar o preço unitário necessário ao resumo, encaminhando-o em `Details.cshtml` a partir de `OrderItemViewModel`.
- Calcular no contexto do detalhe o total estimado como soma de quantidade multiplicada pelo preço unitário, usar `DiscountAmount` como desconto estimado e subtrair o desconto para obter o total após desconto.
- Renderizar um bloco de resumo com os três rótulos definidos pela especificação e valores formatados como moeda pela convenção atual (`ToString("C")`). Remover o card isolado de desconto.
- Preservar a apresentação das informações de cliente e as demais áreas, abas e ações existentes.
- Não adicionar persistência, endpoint, dependência ou regra nova de domínio.

## Arquitetura e contratos

- Fluxo de dados: domínio `Order` → `OrderQueryService` / `OrderDetailViewModel` → `Views/Orders/Details.cshtml` → `OrderDetailsPage.OrderItemRow` → resumo renderizado.
- Dados existentes: `OrderItemViewModel` já contém `Quantity`, `UnitPrice` e `Currency`; `OrderDetailViewModel` já contém `DiscountAmount`.
- Alteração de contrato interna: adicionar ao `OrderItemRow` o valor de preço unitário (e, se necessário para consistência de formatação, a moeda). Atualizar o ponto de construção na view Razor e os usos/testes existentes do record.
- A moeda padrão atual da aplicação é exibida com `ToString("C")`. A especificação pede compatibilidade com a convenção da interface; a implementação deve preservar essa formatação e não introduzir conversão cambial.
- Não há escrita, concorrência, migração, novo tratamento de erro ou telemetria envolvidos nessa mudança de leitura.

## Alternativas consideradas

- Calcular o total dentro de `OrderQueryService` e ampliar `OrderDetailViewModel`: não escolhido porque os itens já são encaminhados à tela e esse total é apenas uma composição de apresentação, não um novo dado persistido ou regra de domínio.
- Calcular novamente o total na view MVC e repassá-lo como parâmetro separado: não escolhido porque o componente já possui coleção de itens e pode manter o resumo coeso com sua apresentação.
- Alterar entidades ou persistência para armazenar totais: fora do escopo; os valores são derivados dos itens e desconto existentes.

## Riscos e compatibilidade

- O record `OrderItemRow` pode ter outros pontos de construção em testes; todos devem ser ajustados junto com a inclusão do preço unitário.
- A cultura usada por `ToString("C")` determina o símbolo e a apresentação. Reutilizar a convenção existente evita divergência, embora não selecione explicitamente BRL por pedido.
- Desconto maior que o total produz total após desconto negativo. Esse comportamento foi esclarecido e corresponde à subtração direta já exibida no resumo do novo pedido.
- A soma usa os dados atuais de quantidade e preço unitário dos itens; não altera pedidos, valores persistidos ou acertos financeiros.

## Estratégia de testes

- Atualizar/adicionar teste de renderização do `OrderDetailsPage` cobrindo a presença dos três rótulos e os valores monetários calculados para mais de um item e desconto.
- Cobrir desconto zero e desconto acima do total, verificando respectivamente total líquido igual ao total estimado e resultado negativo.
- Verificar que o card isolado `Desconto` não aparece e que o conteúdo de cliente/abas/itens permanece renderizado.
- Atualizar os testes de construção do `OrderItemRow` para fornecer preço unitário e moeda conforme o contrato implementado.
- Na implementação, executar os gates locais configurados em `.spectro/config.yaml` (build, testes, segurança de pacotes e cobertura); os gates configurados são requisito do projeto. Nenhum gate foi executado durante este planejamento.

## Rastreabilidade

| Requisito | Critério de aceite | Tarefa |
|---|---|---|
| `FR-001`, `NFR-001` | `AC-001` | `TASK-002` |
| `FR-002`, `CON-002` | `AC-002`, `AC-003`, `AC-004` | `TASK-001`, `TASK-002`, `TASK-003` |
| `FR-003` | `AC-005` | `TASK-002`, `TASK-003` |
| `CON-001` | `AC-006` | `TASK-002`, `TASK-003` |
