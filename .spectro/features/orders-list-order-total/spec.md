<!-- spectro-managed: true -->
# Especificação: Valor total na lista de pedidos

## Problema e objetivo

- Problema: na tabela de visão geral de todos os pedidos, a coluna `Descontos` ocupa espaço para um valor que o usuário deseja substituir pela consulta do valor total do pedido.
- Objetivo: apresentar na tabela geral dos pedidos uma coluna `Valor total do pedido` no lugar da coluna `Descontos`.

## Escopo

### Incluído

- Substituir, na tabela da visão geral de todos os pedidos, a coluna `Descontos` pelo rótulo `Valor total do pedido`.
- Exibir em cada linha o valor total correspondente ao pedido.

### Excluído

- Alterar o cálculo ou a persistência de descontos e totais.
- Alterar outras telas, incluindo o detalhe do pedido, ou as demais colunas e ações da tabela.
- Alterar criação, edição ou liquidação financeira dos pedidos.

## Requisitos

### Requisitos funcionais

- `FR-001`: A tabela da visão geral de todos os pedidos deve exibir a coluna `Valor total do pedido` em substituição à coluna `Descontos`.
- `FR-002`: Cada linha deve exibir, na nova coluna, o valor líquido do pedido, calculado como a soma de quantidade vezes preço unitário de todos os itens menos o desconto monetário registrado no pedido; quando não houver desconto, considerar zero.

### Requisitos não funcionais

- `NFR-001`: O valor deve seguir a formatação monetária já adotada pela interface.

### Restrições

- `CON-001`: A mudança deve ficar restrita à apresentação da tabela geral de pedidos e aos dados já disponíveis ou necessários para exibir o valor nela.
- `CON-002`: A mudança não deve alterar regras de negócio, persistência ou liquidação financeira.

## Critérios de aceite

- `AC-001` (`FR-001`): Dada a tela com a visão geral de todos os pedidos, quando a tabela for exibida, então haverá a coluna `Valor total do pedido` e não haverá a coluna `Descontos`.
- `AC-002` (`FR-002`, `NFR-001`): Dado um pedido listado, quando o usuário consultar sua linha, então a nova coluna exibirá, em formato monetário compatível com a interface, a soma de quantidade vezes preço unitário de todos os itens menos o desconto monetário registrado.
- `AC-003` (`CON-001`, `CON-002`): Dada a tabela atual, após a mudança as demais colunas e ações permanecerão disponíveis, sem alteração das regras de cálculo ou liquidação.
- `AC-004` (`FR-002`): Dado um pedido sem desconto, quando sua linha for exibida, então o desconto considerado será zero e o valor líquido será igual à soma de quantidade vezes preço unitário de todos os itens.

## Riscos, dependências e perguntas abertas

- Dependência: a tabela e os dados apresentados atualmente na tela de visão geral de pedidos.
- Decisão registrada em `CL-001`: a coluna exibe o valor líquido após subtrair o desconto monetário registrado.
