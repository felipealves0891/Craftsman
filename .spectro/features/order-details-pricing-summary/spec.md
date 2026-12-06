<!-- spectro-managed: true -->
# Especificação: Resumo de valores no detalhe do pedido

## Problema e objetivo

- Problema: a tela de detalhes do pedido apresenta o desconto em um card separado, sem reunir os valores comerciais em um resumo como o exibido no formulário de novo pedido.
- Objetivo: substituir o card de desconto por um bloco de resumo que permita consultar o total estimado, o desconto estimado e o total após o desconto do pedido.

## Escopo

### Incluído

- Remover da tela `/orders/details/{id}` o card isolado de desconto.
- Exibir no detalhe um bloco de resumo visualmente semelhante ao resumo do formulário de novo pedido.
- Apresentar os valores com os rótulos `Total estimado`, `Desconto estimado` e `Total após o desconto`.
- Exibir os valores em formato monetário compatível com a interface existente.

### Excluído

- Alterar como pedidos são criados, editados, persistidos ou liquidados financeiramente.
- Alterar a fórmula ou as regras de negócio de cálculo de itens, descontos ou totais.
- Alterar as demais informações, abas ou ações da tela de detalhes do pedido.

## Requisitos

### Requisitos funcionais

- `FR-001`: A tela de detalhes de um pedido deve substituir o card isolado de desconto por um bloco de resumo de valores.
- `FR-002`: O bloco de resumo deve apresentar `Total estimado`, `Desconto estimado` e `Total após o desconto` para o pedido exibido. O total estimado corresponde à soma de quantidade multiplicada pelo preço unitário de cada item; o desconto estimado corresponde ao valor monetário de desconto registrado no pedido, ou zero quando não houver desconto; o total após o desconto corresponde ao total estimado menos o desconto estimado.
- `FR-003`: Os valores do resumo devem ser apresentados em formato monetário compatível com a convenção atual da interface.

### Requisitos não funcionais

- `NFR-001`: O bloco deve seguir uma apresentação visual semelhante ao resumo do formulário de novo pedido e manter rótulos legíveis.

### Restrições

- `CON-001`: A alteração deve permanecer limitada à apresentação do detalhe do pedido e aos dados já disponíveis para essa tela.
- `CON-002`: A mudança não altera regras de criação, persistência ou liquidação financeira; os valores exibidos são uma composição para consulta dos itens e do desconto registrados no pedido.

## Critérios de aceite

- `AC-001` (`FR-001`, `NFR-001`): Dado um pedido existente, quando o usuário abrir `/orders/details/{id}`, então não verá mais o card isolado identificado como `Desconto` e verá um bloco de resumo de valores semelhante ao do formulário de novo pedido.
- `AC-002` (`FR-002`): Dado um pedido, quando o resumo for exibido, então conterá os rótulos `Total estimado`, `Desconto estimado` e `Total após o desconto`; o total estimado será a soma de quantidade vezes preço unitário de todos os itens, e o desconto estimado será o valor monetário registrado para o desconto.
- `AC-003` (`FR-002`): Dado um pedido sem desconto, quando o resumo for exibido, então o desconto estimado será zero e o total após o desconto será igual ao total estimado.
- `AC-004` (`FR-002`): Dado um pedido cujo desconto registrado seja maior que o total estimado, quando o resumo for exibido, então o total após o desconto será a subtração direta e poderá ser negativo, em consistência com o resumo do formulário de novo pedido.
- `AC-005` (`FR-003`): Dado qualquer valor exibido no resumo, quando o usuário consultar a tela, então o valor estará formatado como moeda conforme a convenção já usada pela interface.
- `AC-006` (`CON-001`): Dado o detalhe de um pedido, quando a mudança estiver aplicada, então as demais informações e ações da tela permanecerão disponíveis conforme o comportamento existente.

## Riscos, dependências e perguntas abertas

- Dependência: a tela de detalhes e o formulário de novo pedido existentes, que servem como referência de apresentação e de dados.
- Decisão: as fórmulas de apresentação foram consolidadas a partir do resumo do formulário de novo pedido e dos dados do domínio; ver `clarifications.md`.
- Pergunta: nenhuma pergunta bloqueante remanescente.
