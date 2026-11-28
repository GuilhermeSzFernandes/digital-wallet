![CI](https://github.com/GuilhermeSzFernandes/digital-wallet/actions/workflows/ci.yml/badge.svg)
## Business Rules
- Transferencias com valores <= 0 ou com mais de 2 casas é rejeitada com erro "InvalidAmount"
- Uma conta não pode transferir para ela mesma dando erro "InvalidRecipient"
- Contas bloqueadas em razão de Bloqueio Judicial, Administrativo ou Bancario não podem fazer transferencias, mas podem receber depósitos. Erro "AccountBlocked" em caso de tentativa
- Contas com bloqueio de investigação Judicial não podem fazer movimentações do saldo (não pode enviar nem receber), retornando com o erro "AccountUnderInvestigation".
- Contas não podem fazer transeferencias onde o valor da transferencia é maior que o saldo em conta, retornando o erro "InsufficientFunds" e sem alterar o saldo.
- Sem limite por transferência ou diário nesta versão
- Quando várias transferências chegam ao mesmo tempo, só passa o que o saldo cobre, e o saldo nunca fica negativo.
- Em caso de instabilidade de rede por parte do usuário, o servidor deve fazer um tratamento de erros da seguinte forma:
    - Nunca chegou: a Idempotency-Key nunca chegou no servidor, então a gente deve processar normalmente essa tentativa.
    - Terminou com sucesso: devolve a mesma resposta guardada
    - Terminou com erro: devolve a mesma resposta guardada
    - Se ainda está processando, a gente dá um conflito de andamento 409 para que ele tente novamente depois.
    - Se é a mesma chave, mas com valor ou destino diferente, a gente dá um erro 422 de chave já foi usada para outra operação.