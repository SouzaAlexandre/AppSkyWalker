# Regras de Execução da IA

## objective
- Padronizar leitura, atualização de contexto ativo e formato de saída.

## scope
- Aplica-se a todo o repositório.
- Documentação operacional em `/.github/ai`.
- Histórico em `/.github/history`.

## read_order
1. `/.github/ai/rules.md`
2. `/.github/ai/runtime_context.md`
3. `/.github/ai/current_plan.md`
4. `/.github/ai/decision_log.md`

## write_strategy
- Atualizar primeiro:
  1. `/.github/ai/runtime_context.md`
  2. `/.github/ai/current_plan.md`
  3. `/.github/ai/decision_log.md`
- Criar snapshot em `/.github/history` quando ocorrer:
  - incident_analysis
  - architecture_assessment
  - migration_gap_analysis
  - milestone_documentation

## history_pattern
- Nome de arquivo: `yyyymmdd_hhmmss_nome-do-arquivo.md`

## output_format
- Preferir:
  - summary_table
  - evidence_list
  - action_list
  - checklist
- Evitar:
  - long_explanatory_prose
  - duplicated_context
  - repeated_rules

## mandatory_sections
- objective
- scope
- evidence
- findings
- hypotheses
- next_actions
- updates_to_active_context

## evidence
- Regras derivadas da configuração informada pelo usuário em 2026-04-13.

## findings
- Não havia estrutura prévia em `/.github`.

## hypotheses
- O fluxo será usado como contexto operacional para próximas tarefas técnicas.

## next_actions
- Manter `runtime_context`, `current_plan` e `decision_log` atualizados a cada execução relevante.

## prompt_history_rule
- A cada novo prompt recebido, registrar em `/.github/history/prompts_history.yaml`.
- Formato YAML otimizado (chaves curtas, sequência em lista):
  - `- t: "YYYY-MM-DD HH:MM:SS"`
  - `  p: "<prompt>"`
- Registrar antes das alterações técnicas principais da tarefa corrente.

## updates_to_active_context
- Documento inicial criado.
