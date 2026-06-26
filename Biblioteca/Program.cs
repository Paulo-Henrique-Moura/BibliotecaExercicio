using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Biblioteca";
            Biblioteca biblioteca = new Biblioteca();

            while (true)
            {
                Console.WriteLine("#1 - Lista livros.");
                Console.WriteLine("#2 - Adicionar livro.");
                Console.WriteLine("#3 - Remover livro.");
                Console.WriteLine("#4 - Emprestar livro.");
                Console.WriteLine("#5 - Devolver livro.");
                Console.WriteLine("#6 - Procurar livro por titulo.");
                Console.WriteLine("#7 - Listar Livros por autor.");
                Console.WriteLine("#8 - Listar livros disponiveis para emprestimo.");
                Console.WriteLine("#9 - Sair.");
                Console.Write("Opção: ");
                int opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.Clear();
                        biblioteca.ListarLivros();
                        Console.WriteLine();
                        break;
                    case 2:
                        Console.Clear();
                        Console.Write("Titulo: ");
                        string titulo = Console.ReadLine();
                        Console.Write("Autor: ");
                        string autor = Console.ReadLine();
                        Console.Write("Ano: ");
                        int ano = int.Parse(Console.ReadLine());
                        biblioteca.AdicionarLivros(new Livro(titulo, autor, ano));
                        Console.WriteLine();
                        break;
                    case 3:
                        Console.Clear();
                        biblioteca.ListarLivros();
                        Console.WriteLine();
                        Console.Write("Indice: ");
                        int indice = int.Parse(Console.ReadLine());
                        biblioteca.RemoverLivro(indice);
                        Console.WriteLine();
                        break;
                    case 4:
                        Console.Clear();
                        biblioteca.ListarLivros();
                        Console.WriteLine();
                        Console.Write("Indice do livro: ");
                        int emp = int.Parse(Console.ReadLine());
                        biblioteca.Emprestimo(emp);
                        Console.WriteLine();
                        break;
                    case 5: 
                        Console.Clear();
                        biblioteca.ListarLivros();
                        Console.WriteLine();
                        Console.Write("Indice do livro: ");
                        int dev = int.Parse(Console.ReadLine());
                        biblioteca.Devolucao(dev);
                        Console.WriteLine();
                        break;
                    case 6:
                        Console.Clear();
                        Console.Write("Titulo: ");
                        string tit = Console.ReadLine();
                        biblioteca.BuscarTitulo(tit);
                        Console.WriteLine();
                        break;
                    case 7:
                        Console.Clear();
                        Console.Write("Autor: ");
                        string aut = Console.ReadLine();
                        biblioteca.LivrosAutor(aut);
                        Console.WriteLine();
                        break;
                    case 8:
                        Console.Clear();
                        biblioteca.ListarDisponiveis();
                        Console.WriteLine();
                        break;
                    case 9:
                        return;
                    default:
                        Console.WriteLine("Opçao invalida!");
                        Console.WriteLine();
                        break;
                }
            }
        }
    }
}
