using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Biblioteca
    {
        List<Livro> livros = new List<Livro>()
        {
            new Livro("Harry Potter e a Pedra Filosofal", "JK Rowling", 2001),
            new Livro("1984", "George Orwell", 1949),
            new Livro("Romel e Julieta", "William Shakespeare", 1597)
        };

        public void ListarLivros()
        {
            for (int i = 0; i < livros.Count; i++)
            {
                Console.WriteLine($"#{i + 1} {livros[i]} - Titulo: {livros[i].Titulo}, Autor: {livros[i].Autor}, " +
                    $"Ano: {livros[i].Ano}");
            }
        }

        public void AdicionarLivros(Livro livro)
        {
            livros.Add(livro);
        }

        public void RemoverLivro(int indice)
        {
            if (indice - 1 >= livros.Count)
            {
                Console.WriteLine();
                Console.WriteLine("## Indice invalido! ##");
                return;
            }

            if (indice - 1 < 0)
            {
                Console.WriteLine();
                Console.WriteLine("## Indice invalido! ##");
                return;
            }

            livros.RemoveAt(indice - 1);
        }

        public void Emprestimo(int indice)
        {
            if (indice - 1 >= livros.Count)
            {
                Console.WriteLine();
                Console.WriteLine("## Indice invalido! ##");
                return;
            }

            if (indice - 1 < 0)
            {
                Console.WriteLine();
                Console.WriteLine("## Indice invalido! ##");
                return;
            }

            livros[indice - 1].Emprestimo();
        }

        public void Devolucao(int indice)
        {
            if (indice - 1 >= livros.Count)
            {
                Console.WriteLine();
                Console.WriteLine("## Indice invalido! ##");
                return;
            }

            if (indice - 1 < 0)
            {
                Console.WriteLine();
                Console.WriteLine("## Indice invalido! ##");
                return;
            }

            livros[indice - 1].Devolucao();
        }

        public void BuscarTitulo(string titulo)
        {
            int count = 0;
            for (int i = 0; i < livros.Count; i++)
            {
                if (livros[i].Titulo.IndexOf(titulo, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine($"#{i + 1} {livros[i]} - Titulo: {livros[i].Titulo}, Autor: {livros[i].Autor}, " +
                    $"Ano: {livros[i].Ano}");
                    count++;
                }
            }

            if (count == 0)
            {
                Console.WriteLine("Não encontrado!");
                return;
            }
        }

        public void LivrosAutor(string autor)
        {
            int count = 0;
            for (int i = 0; i < livros.Count; i++)
            {
                if (livros[i].Autor.IndexOf(autor, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine($"#{i + 1} {livros[i]} - Titulo: {livros[i].Titulo}, Autor: {livros[i].Autor}, " +
                    $"Ano: {livros[i].Ano}");
                    count++;
                }
            }

            if (count == 0)
            {
                Console.WriteLine("Não encontrado!");
                return;
            }
        }

        public void ListarDisponiveis()
        {
            foreach (var livro in livros)
            {
                if (livro.Disponibilidade())
                {
                    Console.WriteLine($"Titulo: {livro.Titulo}, Autor: {livro.Autor}, " +
                    $"Ano: {livro.Ano}");
                }
            }
        }
    }
}
