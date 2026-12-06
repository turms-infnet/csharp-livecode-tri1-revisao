// "namespace" = o "sobrenome" do nosso código. Todos os arquivos do projeto usam o mesmo.
// O ponto e vírgula no final (file-scoped namespace) vale para o ARQUIVO INTEIRO,
// então não precisamos de chaves { } extras.
namespace CsharpLivecodeTri1Revisao;

// INTERFACE = um CONTRATO.
// Ela só diz O QUE uma classe precisa saber fazer, nunca COMO.
// Por convenção, o nome de toda interface começa com a letra "I".
//
// Em Python você faria isso "no olho" (duck typing). Em C# o contrato é obrigatório:
// quem assinar este contrato PRECISA ter o método abaixo, senão o código nem compila.
public interface INotificavel
{
    // Só a "assinatura" do método: sem corpo, sem chaves.
    //   void   -> não devolve nada
    //   string -> o parâmetro "mensagem" é um texto
    void EnviarNotificacao(string mensagem);
}
