using System;
using System.Net;        // NetworkCredential mora aqui (usuário + senha)
using System.Net.Mail;   // MailMessage, MailAddress e SmtpClient moram aqui

namespace CsharpLivecodeTri1Revisao;

// Caixa de ferramentas para ENVIAR E-MAIL DE VERDADE pelo Gmail.
// É "public static class" (igual ao CpfHelper): não guarda dados de objetos,
// só oferece uma ferramenta: ServicoEmail.Enviar(...)
//
// ======================================================================
//  ATENÇÃO: colocar e-mail e senha DIRETO NO CÓDIGO não é o modo mais seguro.
//  Código costuma ir para o GitHub, e quem lê o arquivo lê a sua senha.
//  Fazemos assim aqui só para simplificar o aprendizado. No futuro vamos
//  aprender o jeito profissional: variáveis de ambiente e configurações do
//  projeto. Enquanto isso:
//    - use sempre uma SENHA DE APP (nunca a senha normal da sua conta);
//    - NÃO suba este arquivo para o GitHub com a senha preenchida.
//
//  COMO ATIVAR O ENVIO REAL (passo a passo)
//  1) Crie uma SENHA DE APP na sua conta Google
//     (precisa da verificação em duas etapas ativada):
//         https://myaccount.google.com/apppasswords
//  2) Abaixo, troque "SEU GMAIL" pelo seu e-mail e "SUA SENHA DE APP"
//     pela senha de app que o Google gerou.
//  3) Rode o programa e use "Enviar Mensagem".
//
//  Enquanto os textos "SEU GMAIL" e "SUA SENHA DE APP" não forem trocados,
//  o envio dá erro ("✘ Erro ao enviar e-mail"). É esperado: o programa não
//  quebra, o try/catch só mostra o motivo na tela.
// ======================================================================
public static class ServicoEmail
{
    // "static readonly" = campo da classe (static), com a "etiqueta" colada (readonly):
    // o valor é lido UMA vez, quando o programa começa, e não troca mais.
    private static readonly string SmtpServer = "smtp.gmail.com";
    private static readonly int SmtpPort = 587;

    // O seu e-mail do Gmail e a SENHA DE APP (não é a senha normal da conta).
    // Troque os dois textos pelos seus dados para enviar de verdade.
    private static readonly string EmailRemetente = "SEU GMAIL";
    private static readonly string SenhaApp = "SUA SENHA DE APP"; // Visite https://myaccount.google.com/apppasswords para criar

    // Nome que aparece como remetente na caixa de entrada de quem recebe.
    private static readonly string NomeRemetente = "Sistema de Clientes";

    // ---------------------------------------------------------------
    // Enviar
    //   void -> só executa a ação e mostra o resultado na tela.
    //   Três parâmetros normais (cópias): nome, e-mail e texto do destinatário.
    // ---------------------------------------------------------------
    public static void Enviar(string nomeDestinatario, string emailDestinatario, string mensagem)
    {
        // try/catch: se a internet cair, a senha estiver errada ou o e-mail do
        // destinatário for inválido, o programa mostra o erro em vez de "explodir".
        try
        {
            // "using (...) { }" = ao terminar o bloco, o objeto é fechado/liberado sozinho.
            // MailMessage = a carta (de quem, para quem, assunto, texto).
            using (MailMessage carta = new MailMessage())
            {
                carta.From = new MailAddress(EmailRemetente, NomeRemetente);
                carta.To.Add(emailDestinatario);
                carta.Subject = "Notificação de Sistema";
                carta.Body = $"<h1>Olá, {nomeDestinatario}!</h1><br>{mensagem}";
                carta.IsBodyHtml = true; // true = o texto pode ter HTML (<h1>, <br>...)

                // SmtpClient = o "carteiro" que entrega a carta no servidor do Gmail.
                using (SmtpClient carteiro = new SmtpClient(SmtpServer, SmtpPort))
                {
                    // Credenciais = usuário e senha para o servidor aceitar o envio.
                    carteiro.Credentials = new NetworkCredential(EmailRemetente, SenhaApp);
                    carteiro.EnableSsl = true; // conexão criptografada

                    carteiro.Send(carta); // ENVIA de verdade (pode demorar alguns segundos)
                }
            }

            Console.WriteLine($"   ✔ E-mail enviado para {emailDestinatario}!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✘ Erro ao enviar e-mail: {ex.Message}");
        }
    }
}
