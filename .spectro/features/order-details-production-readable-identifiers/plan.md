<!-- spectro-managed: true -->
# Plano: Identificadores legíveis na produção do detalhe do pedido

## Contexto e objetivo técnico

A aba `Producao` de `OrderDetailsPage` recebe tarefas já projetadas pelo `OrderQueryService`. A tabela renderiza `task.Id` e `task.ProductId` diretamente. O objetivo é alterar somente o texto visível: prefixo de oito caracteres do ID da tarefa e nome do produto, com ID como fallback se o nome estiver vazio. O ID completo continua sendo usado no POST de ações.

A consulta de produtos já está disponível pelo `IProductRepository`, injetado em `OrderQueryService`. Como `Product.Name` é obrigatório no domínio, nomes persistidos vazios são tratados por uma projeção de leitura que evita materializar o agregado, preservando sua invariável.

## Solução proposta

- Projetar o nome do produto em cada tarefa no fluxo de `OrderQueryService.GetDetailAsync`, usando os produtos associados aos IDs de produto das tarefas.
- Usar `IProductRepository.GetNamesByIdsAsync` com os IDs distintos das tarefas. A infraestrutura projeta diretamente `id` e `name` com uma consulta sem rastreamento, sem materializar agregados `Product` ou carregar fichas técnicas.
- Se o nome obtido for vazio ou composto apenas por espaços, apresentar o ID completo do produto. Se não houver produto correspondente no catálogo, apresentar também o ID como fallback para manter a célula informativa; esse caso é degradação de leitura e não altera associação persistida.
- Passar o texto de produto para `ProductionTaskRow` e renderizá-lo. Renderizar o ID da tarefa usando somente os oito primeiros caracteres de sua representação textual.
- Manter o ID completo nas propriedades/valores ocultos enviados pelas ações; não substituir identificadores nos contratos de processamento.

## Arquitetura e contratos

- **Consulta:** `OrderQueryService.GetDetailAsync` compõe dados de pedido, tarefas, envios e catálogo. Nenhuma alteração de persistência ou domínio é necessária.
- **Modelo de apresentação:** adicionar o nome/texto de produto ao item de tarefa usado no detalhe, sem alterar o contrato de listagem do calendário.
- **Componente:** `OrderDetailsPage.razor` recebe um `ProductionTaskRow` com `Id` completo e texto de produto; apenas a célula visual do ID usa o prefixo.
- **Dados:** leitura via repositório existente. Sem migração, novo pacote, endpoint, estado mutável ou mudança de regra de produção.
- **Falhas:** propagação de falhas de consulta segue o comportamento atual do detalhe; produto ausente ou nome vazio recebe fallback visual pelo ID.
- **Concorrência/observabilidade:** somente leitura em requisição existente; sem novos efeitos colaterais ou logs.

## Alternativas consideradas

- Buscar o produto individualmente para cada tarefa: rejeitada por gerar consultas repetidas. A projeção focada evita carregar produtos não relacionados e suas fichas técnicas.
- Carregar a relação de produto junto com cada tarefa: não há navegação de produto no contrato atual de `ProductionTask`/repositório; acrescentá-la atravessaria camadas para uma necessidade exclusivamente de apresentação.
- Truncar o ID no modelo ou no campo enviado à ação: rejeitada porque poderia quebrar a identificação da tarefa no POST.

## Riscos e compatibilidade

- `Product` rejeita `Name` vazio no construtor. A consulta de apresentação usa uma projeção de dados persistidos por ID e não materializa o agregado, permitindo fallback pelo ID sem enfraquecer essa regra.
- A projeção é restrita aos IDs das tarefas, não carrega produtos não relacionados nem fichas técnicas.
- IDs de tarefa são GUIDs e sempre excedem oito caracteres; ainda assim, a apresentação deve ser defensiva para valores menores no componente se sua lógica for isolada.
- Nenhum contrato externo, esquema, dado persistido ou regra de status muda.

## Estratégia de testes

- Atualizar testes de `OrderQueryService` para confirmar nome projetado para tarefas do pedido e fallback para ID quando o produto estiver ausente ou tiver nome persistido vazio, sem violar invariantes do domínio.
- Atualizar testes de renderização de `OrderDetailsPage`: prefixo de oito caracteres visível, texto do produto visível, ID completo mantido no campo oculto da ação, e colunas de quantidade/status/ações preservadas.
- Executar os gates Spectro configurados após implementação, incluindo build, testes, segurança de pacotes e cobertura. Esta etapa de planejamento não executa gates.

## Rastreabilidade

| Requisito | Critério de aceite | Tarefa |
|---|---|---|
| `FR-001` | `AC-001` | `TASK-002` |
| `FR-002` | `AC-002` | `TASK-001`, `TASK-002` |
| `FR-003`, `CON-002` | `AC-003` | `TASK-002` |
| `FR-004` | `AC-004` | `TASK-002`, `TASK-003` |
| `NFR-001`, `CON-001` | `AC-001`–`AC-004` | `TASK-001`–`TASK-003` |


