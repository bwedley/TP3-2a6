namespace TP3_2a6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ingresso i = new Ingresso();
            i.NomeDoShow = "Stand-Up Thiago Ventura";
            i.Preco = 30;
            i.QuantidadeDisponivel = 150;
            Console.WriteLine("----------------Informações atuais----------------");
            i.ExibirInformacoes();
            i.AlterarPreco(50);
            i.AlterarQuantidade(30);
            Console.WriteLine("----------------Informações atualizadas----------------");
            i.ExibirInformacoes();

            Console.WriteLine("----------------Informações atuais----------------");
            Ingresso iconstrutor = new Ingresso("Construtor Show", 10, 2000);
            iconstrutor.ExibirInformacoes();
            //Para ver o motivo do construtor trazer facilidade na criação de objetos é só olhar acima
            //No primeiro objeto precisei escrever 3 linhas de código para setar cada informação e mais uma linha para exibir
            //Com o construtor eu setei as informações e exibi tudo com duas linhas apenas.


        }
    }
}
