<!-- spectro-managed: true -->
# Plano: Endereço do cliente no pedido manual

## Contexto e objetivo técnico

O domínio `Customer` e a tabela `customers` já possuem endereço opcional, e `ICustomerRepository.UpdateAddressAsync` atualiza esse campo sem sobrescrever outros dados. `ManualOrdersController` apresenta o mesmo formulário para criação e edição por meio de `Create.cshtml` e do componente Razor estático `ManualOrderCreatePage`. `ManualOrderService.GetInputAsync` projeta os dados do cliente vinculado; `ResolveCustomerAsync` resolve o cadastro por nome normalizado e atualmente só considera nome, telefone e e-mail.

O objetivo é transportar endereço pelo formulário de criação/edição, associá-lo ao cadastro do cliente, carregar o valor atual ao editar e validar a dependência do nome. A especificação e `clarifications.md` estão suficientemente esclarecidas, incluindo a decisão de rejeitar endereço sem nome.

## Solução proposta

- Acrescentar `CustomerAddress` opcional a `ManualOrderInputModel`, apresentar um campo de texto livre identificado como endereço no bloco Cliente de `ManualOrderCreatePage.razor` e encaminhar o parâmetro em `Create.cshtml`. Manter o mecanismo de formulário compartilhado, o método POST, a autorização Write e o token antiforgery existentes. O Razor deve continuar codificando o valor na saída.
- Projetar `order.Customer?.Address` em `GetInputAsync`, para preencher a edição. Nas respostas por erro, o controller já reapresenta o mesmo modelo recebido; o novo campo deve seguir esse fluxo sem ser substituído por dados de clientes sugeridos.
- Atualizar `ResolveCustomerAsync` para considerar endereço como dado de cliente. Se houver endereço não vazio sem nome, rejeitar antes de persistir e retornar mensagem de validação associada ao campo/endereço. Nome e endereço em branco mantêm o cliente ausente. Para novo cliente, criar `Customer` com o endereço usando o construtor existente. Para cliente existente, preservar a atualização de contato atual e chamar `UpdateAddressAsync` somente quando endereço não estiver em branco; omissão ou espaços em branco preservam o valor cadastrado. A identificação continua sendo `CustomerNormalizer.NormalizeName`.
- Evitar persistência sem vínculo: a validação de nome/endereço deve ocorrer antes das gravações de cliente e pedido. Não criar endereço próprio do pedido nem alterar esquema, migrações, detalhes do pedido ou interfaces de clientes.
- Remover endereço dos diagnósticos: `CreateLog(input)` hoje retém o modelo completo da criação, e a trilha de erros de `ModelState` serializa objetos de entrada. Ajustar o payload de log e os detalhes de validação para registrar somente metadados necessários, sem valor submetido ou endereço. Manter `LogData` da edição com seu payload de metadados, sem adicionar valores pessoais a passos/exceções. As mensagens devem informar a regra sem ecoar o texto informado.

## Arquitetura e contratos

- **App / interface:** `ManualOrderInputModel`, `ManualOrdersController`, `Views/ManualOrders/Create.cshtml` e `Components/ManualOrders/ManualOrderCreatePage.razor`. Um novo parâmetro nullable conecta o input model ao campo HTML; os formulários POST permanecem protegidos como hoje.
- **App / aplicação:** `ManualOrderService.GetInputAsync` lê o endereço da navegação do pedido carregado; `ResolveCustomerAsync` aplica regra de vínculo e chama o contrato existente `ICustomerRepository`. A criação e a edição usam o mesmo resolvedor.
- **Domínio e infraestrutura:** `Customer` já aceita endereço e o repositório já tem inserção, atualização explícita e materialização desse dado. Nenhuma alteração de domínio, persistência ou migração é prevista.
- **Falhas:** campo de endereço preenchido com nome ausente deve produzir erro de validação legível e impedir salvamento. Endereço omitido/vazio é ausência de atualização, não comando de exclusão. Falhas de cliente inexistente e erros de persistência seguem contratos existentes, sem incluir endereço na mensagem ou log.
- **Consistência:** resolução/alteração de cliente usa o mesmo `IUnitOfWork` do fluxo de pedido. A tarefa deve confirmar o comportamento efetivo de SaveChanges na criação e edição e evitar que uma falha posterior do pedido deixe endereço sem pedido associado, conforme os limites transacionais existentes. Não ampliar a transação além do padrão atual sem evidência necessária.
- **Observabilidade:** logs podem manter operação, correlation ID, ID do pedido, estado válido/inválido e nomes de campos com erro, mas não valores tentados, endereço ou objetos completos de `ModelState`.
- **Concorrência:** a atualização de endereço segue a semântica atual de última gravação efetivada de `UpdateAddressAsync`; não é introduzida política nova de concorrência.

## Alternativas consideradas

- Reutilizar a entidade e o repositório de clientes evita duplicação e é compatível com a feature `add-customer-address`; adicionar um endereço de entrega ao pedido contradiz `CON-002`.
- Preencher o endereço de edição a partir do `Customer` do pedido segue o caminho de leitura atual. Não se propõe busca adicional por nome nem preenchimento automático dos outros contatos.
- Atualizar endereço somente quando não vazio preserva a regra de omissão estabelecida. Tratar string vazia como exclusão exigiria um comando explícito de remoção que não está no escopo.
- Não adicionar limite de caracteres: a especificação não aprovou um limite de negócio e a persistência existente é texto livre.

## Riscos e compatibilidade

- O endereço precisa ser considerado na regra `hasCustomerData`; caso contrário, um endereço sem outros campos poderia ser silenciosamente ignorado. A validação de nome deve anteceder qualquer escrita.
- A edição reutiliza o valor atual do cliente; enviar o campo vazio deliberadamente equivale a omissão e preserva o endereço. Essa semântica está definida em `FR-003`/`CON-003`.
- A criação registra `input` e erros do `ModelState` em `LogData`; incluir o campo sem revisar ambos causaria exposição de dado pessoal. A cobertura deve inspecionar logs em sucesso e falha de validação/operação.
- Caracteres HTML devem permanecer texto codificado na renderização. O POST deve manter antiforgery e política de escrita já existentes.
- As opções de cliente atuais só contêm nome, telefone e e-mail; não devem ser ampliadas para auto-preencher endereço, pois isso está fora do escopo.
- Sem alteração de esquema, não há risco de migração. A persistência depende de comportamento já coberto pela feature anterior; regressões devem ser verificadas nos testes da aplicação e do repositório.

## Estratégia de testes

- Testes do componente e do contrato da view: campo com label/id/name apropriados, texto livre, valor fornecido, codificação de caracteres especiais, form action e token antiforgery preservados.
- Testes da aplicação (`ManualOperationsTests`): cliente novo recebe endereço; cliente existente localizado pelo nome normalizado atualiza endereço; omissão/vazio preserva endereço existente; endereço sem nome é rejeitado sem cliente/endereço órfão; endereço sozinho em branco continua não criando cliente; criação e edição preservam endereço na navegação e no `GetInputAsync`.
- Testes do controller/model binding: erros de validação reapresentam o valor submetido em Create e Edit; endereço sem nome exibe mensagem e não persiste. Confirmar autorização/antiforgery no contrato ou testes já existentes, sem alterar as políticas.
- Testes de privacidade: capturar a saída do `LogData` para sucesso e falha e verificar ausência do valor do endereço e de valores tentados do `ModelState`; manter metadados operacionais úteis. Fazer revisão estática dos caminhos de exceção e mensagens.
- Executar os gates configurados em `.spectro/config.yaml` durante a implementação/conclusão: build com warnings como erros, testes, vulnerabilidades e cobertura. Esta etapa de planejamento não executa gates.

## Rastreabilidade

| Requisito | Critério de aceite / validação | Tarefas |
|---|---|---|
| `FR-001` | `AC-001`; renderização e POST opcional em criação e edição | `TASK-001`, `TASK-004` |
| `FR-002` | `AC-002`; cliente novo recuperado com endereço | `TASK-002`, `TASK-004` |
| `FR-003`, `CON-003` | `AC-003`; atualização por nome normalizado e preservação em omissão/vazio | `TASK-002`, `TASK-004` |
| `FR-004` | `AC-004`; valor submetido reapresentado após validação em Create/Edit | `TASK-001`, `TASK-004` |
| `FR-005` | `AC-007`; endereço do cliente projetado no input de edição | `TASK-001`, `TASK-004` |
| `FR-006`, `CON-001`, `CON-002` | `AC-008`; rejeição sem nome e ausência de persistência órfã | `TASK-002`, `TASK-004` |
| `NFR-001` | `AC-005`; inspeção/captura de logs e diagnósticos em sucesso e falha | `TASK-003`, `TASK-004` |
| `NFR-002` | `AC-006`; codificação HTML, POST com antiforgery e autorização existentes | `TASK-001`, `TASK-004` |

## Aprovação

Plano aprovado pelo solicitante em 2026-12-06, com autorização para seguir à implementação. A conclusão permanece sujeita ao estágio de aprovação humana definido em `.spectro/config.yaml`.
