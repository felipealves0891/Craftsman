<!-- spectro-managed: true -->
# Verificação de `manual-order-customer-address`

## Verificações e gates

- `dotnet build --no-restore --warnaserror -v minimal`: passou, zero avisos e zero erros.
- `dotnet test --no-restore --no-build`: passou, 456 aprovados, zero falhas e zero ignorados. A primeira execução no sandbox falhou ao tentar gravar chaves temporárias de Data Protection em `AppData`; a repetição autorizada fora do sandbox passou.
- `dotnet list package --vulnerable`: passou; nenhum pacote vulnerável reportado nos projetos `Craftsman`, `Craftsman.Domains`, `Craftsman.Infra` e `Craftsman.Tests`.
- Gate de cobertura configurado: passou em uma cópia Git local temporária limpa, baseada no `HEAD` atual e com commit sintético apenas nessa cópia para que o script pudesse calcular linhas novas contra `develop`. Nenhum commit ou alteração de índice foi feito no workspace original. Resultado: 90,85% linhas globais (mínimo 85%), 75,63% branches globais (mínimo 60%), 100% linhas novas (mínimo 90%) e 91,67% branches novos (mínimo 85%). A suíte coletada pelo gate também passou com 456 testes.
- `git diff --check`: sem achados nas alterações rastreadas.

## Revisão de segurança

Revisão de segurança: concluída

Escopo revisado: `ManualOrderInputModel`, `ManualOrdersController.Create/Edit`, `ManualOrderService.GetInputAsync/ResolveCustomerAsync`, `Views/ManualOrders/Create.cshtml`, `ManualOrderCreatePage.razor`, testes adicionados e diff da feature.

Verificações executadas: testes direcionados de renderização/codificação, associação e validação, teste de captura de log; suíte completa; build; `dotnet list package --vulnerable`; inspeção estática de autorização, antiforgery, model binding, mensagens de erro e logging. Não foi executado scanner dedicado de segredos.

Achados: nenhum achado crítico ou alto identificado. O campo é texto livre e Razor codifica a saída; as políticas `Read`/`Write` e antiforgery existentes permanecem aplicadas. Logs de criação guardam apenas a operação e nomes de campos inválidos, sem corpo submetido, valores tentados ou mensagens de validação. A regra de endereço sem nome rejeita a operação antes de persistir o cliente ou o pedido.

Riscos residuais / limitações: o endereço continua sujeito aos limites gerais de tamanho da requisição da aplicação; a especificação não define limite de negócio. A atualização explícita de endereços existentes mantém a semântica atual de última gravação efetivada. A busca de segredos foi revisão manual do diff, não scanner especializado. Nenhuma garantia absoluta de segurança é inferida dessas verificações.
