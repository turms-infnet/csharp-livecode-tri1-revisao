![Revisão 1º Trimestre C#](docs/capa.jpg)

# 🚀 C# — Revisão do Trimestre 1: Sistema de Clientes (Console)

Projeto de **console** para revisar, em um único programa, tudo o que vimos no trimestre 1:
**herança, interface, polimorfismo, records, `Dictionary`, `foreach`, tratamento de erros, leitura/escrita de arquivos (normal e streaming) e JSON**.

O programa é um menu que roda no terminal com um laço `while` — *"digite 1 para isso, 2 para aquilo"* — e **não usa nenhum pacote externo** (só o que já vem no .NET).

```text
1 - Adicionar Usuário
2 - Listar Todos os Usuários        (e dentro dela: enviar mensagem / ver histórico)
3 - Buscar Usuário por CPF          (e dentro dela: deletar / enviar mensagem)
4 - Encerrar Programa
```

## 📖 Comece pelo manual

👉 **[`docs/index.html`](docs/index.html)** — abra no navegador (ou online: <https://turms-infnet.github.io/csharp-livecode-tri1-revisao/>). É o passo a passo ilustrado, com cada palavra do código explicada, quizzes e laboratórios.
👉 **[`docs/manual-revisao-tri1.pdf`](docs/manual-revisao-tri1.pdf)** — a mesma coisa pronta para imprimir ou ler offline.

O manual cobre, nesta ordem: ponte Python ➜ C# · como criar métodos (`public`, `static`, `void`, tipo de retorno, parâmetro normal, `ref` e `out`) · o que é `static` · **`readonly`** · **herança × interface × polimorfismo (estático e dinâmico)** · **arquivos e JSON** · o passo a passo do projeto · testes · erros comuns e glossário.

> Para gerar o PDF de novo: abra o `docs/index.html` no Chrome/Edge → `Ctrl + P` → *Salvar como PDF* → marque **"Gráficos de plano de fundo"**.

## 🗂️ Arquivos do projeto

| Arquivo | Para que serve | Conceito |
|---|---|---|
| `Interfaces/INotificavel.cs` | Contrato: quem assinar precisa saber `EnviarNotificacao` | Interface |
| `Helpers/CpfHelper.cs` | Limpar, validar e formatar CPF | `public static class`, métodos com retorno |
| `Models/PessoaRecord.cs` | Molde com nome, telefone, e-mail e CPF | `abstract record`, `init`, construtores |
| `Models/ClienteRecord.cs` | O cliente (herda da pessoa e assina o contrato) | Herança, `: base(...)` |
| `Services/ServicoEmail.cs` | Envia e-mail pelo Gmail | `public static class`, `try/catch`, `static readonly` |
| `Services/GerenciadorClientes.cs` | Guarda os clientes; salva/carrega JSON; grava o histórico | `Dictionary`, `readonly`, `out`, `File`, `StreamWriter/Reader`, `System.Text.Json` |
| `Program.cs` | O menu com `while` + `switch` | `public static void Main`, `foreach`, guard clauses, tipar pela abstração |

```text
csharp-livecode-tri1-revisao/
├── Program.cs                 ← o menu
├── Interfaces/  INotificavel.cs
├── Models/      PessoaRecord.cs, ClienteRecord.cs
├── Services/    GerenciadorClientes.cs, ServicoEmail.cs
└── Helpers/     CpfHelper.cs
```

> Todos os arquivos são **comentados linha a linha**. Leia o código com o manual aberto ao lado.
> Todos os tipos são `public` e todos os arquivos usam o mesmo namespace: `CsharpLivecodeTri1Revisao` (as pastas só organizam, não mudam o namespace).

## ▶️ Como rodar

**Visual Studio:** abra `csharp-livecode-tri1-revisao.slnx` e aperte **Ctrl + F5**.

**Terminal:**
```bash
dotnet run
```

Os dados ficam em dois arquivos, dentro da pasta `arquivos`, ao lado do executável (`bin/Debug/net10.0/arquivos/`):

| Arquivo | O que guarda | Como é gravado |
|---|---|---|
| `arquivos/usuarios.json` | Os clientes | `JsonSerializer.Serialize` + `File.WriteAllText` (escrita normal) |
| `arquivos/historico.txt` | Uma linha por operação | `StreamWriter` em modo append (streaming) |

Apague esses arquivos (ou a pasta `arquivos`) para "zerar" o sistema. A pasta é criada de novo na próxima execução.

## ✉️ E-mail de verdade (opcional)

Enquanto você não configurar, o envio de mensagens mostra **“✘ Erro ao enviar e-mail”** na tela. É esperado: o programa não quebra.

Para enviar de verdade pelo Gmail:

1. Crie uma **senha de app** em <https://myaccount.google.com/apppasswords> (precisa da verificação em duas etapas).
2. Abra o `Services/ServicoEmail.cs` e troque `"SEU GMAIL"` pelo seu e-mail e `"SUA SENHA DE APP"` pela senha de app que o Google gerou.
3. Rode o programa e use *Enviar Mensagem*.

> ⚠️ **Escrever a senha no código não é o modo mais seguro.** Fazemos assim só para simplificar o aprendizado; no futuro vamos aprender variáveis de ambiente e configurações do projeto. Use sempre uma **senha de app** (nunca a senha normal da conta) e **não suba o arquivo para o GitHub com a senha preenchida**.

## 🧪 Roteiro de teste

1. Cadastre uma pessoa com CPF `123.456.789-01` → sucesso.
2. Cadastre outra com o **mesmo** CPF → erro de duplicado.
3. Tente um CPF `abc` ou `123` → erro de CPF inválido.
4. Liste → o CPF aparece mascarado (`123.456.789-**`).
5. Na listagem, escolha **2** → uma notificação para cada cliente (polimorfismo via interface).
6. Na listagem, escolha **3** → o histórico, lido do arquivo linha por linha.
7. Busque pelo CPF com e sem pontos → acha nos dois.
8. Feche o programa e abra de novo → os dados continuam lá (JSON).

## ➡️ Próxima semana: Etapa 9

Vamos evoluir este mesmo projeto com `using`/`IDisposable` (aprofundando o `using` que já apareceu nos streams), o operador `with` (alterar um record sem quebrar a imutabilidade) e `switch` mais elegante.
