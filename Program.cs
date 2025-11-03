
using System;

namespace Variaveis
{
    class Program
    {
        static void Main(string[] args)
        {
            //string sempre tem aspas duplas e ponto e virgula. nao começa com numero o nome da string
            string nomeCompletoPessoa = "Talita Rubens"; 
            // variavel tipo int informa idade ou numeros inteiros
            int idadePessoa = 30;
            // variavel tipo double para valores fracionados
            double salarioPessoa = 1800.89;
            // variavel tipo boolean para dizer se é verdadeiro ou falso.
            bool pessoaBonita = true;

            Console.WriteLine("Aprendendo a Criar Variaveis!");        
            
            Console.WriteLine(nomeCompletoPessoa); //exibe nome completo variavel string
            Console.WriteLine(idadePessoa); //exibe idade variavel int
            Console.WriteLine(salarioPessoa); //exibe salario variavel double
            Console.WriteLine(pessoaBonita);

        }
    }
}

