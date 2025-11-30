using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP3_2a6
{
    internal class Ingresso
    {
        private string _nomeDoShow;
        private double _preco;
        private int _quantidadeDisponivel;

        public Ingresso()
        {
        }

        public Ingresso(string nomeDoShow, double preco, int quantidadeDisponivel)
        {
            _nomeDoShow = nomeDoShow;
            _preco = preco;
            _quantidadeDisponivel = quantidadeDisponivel;
        }

        //Para o exercício 5, criação de getters e setters eu preferi utilizar do método que viemos utilizando em sala de aula, com as declarações abaixo
        //A justificativa é que acho a forma mais limpa, de fácil leitura e fácil criação, até mesmo evitando poluir o método main, já que não há necessidade
        //de chamarmos métodos como SetNomeDoShow ou SetPreco.

        public string NomeDoShow { get => _nomeDoShow; set => _nomeDoShow = value; }
        public double Preco { get => _preco; set => _preco = value; }
        public int QuantidadeDisponivel { get => _quantidadeDisponivel; set => _quantidadeDisponivel = value; }

        public double AlterarPreco(double novoPreco)
        {
            _preco = novoPreco;
            return _preco;
        }

        public int AlterarQuantidade(int novaQuantidade)
        {
            _quantidadeDisponivel = novaQuantidade;
            return _quantidadeDisponivel;
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine("Detalhes do show: ");
            Console.WriteLine($"Nome do show: {NomeDoShow}");
            Console.WriteLine($"Preço do ingresso: {Preco} Reais");
            Console.WriteLine($"Quantidade disponível: {QuantidadeDisponivel} cadeiras");
        }
    }
}
