using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Ano { get; set; }
        private bool Disponivel;

        public Livro(string titulo, string autor, int ano)
        {
            Titulo = titulo;
            Autor = autor;
            Ano = ano;
            Disponivel = true;
        }

        public void Emprestimo()
        {
            if (Disponivel)
            {
                Console.Clear();
                Disponivel = false;
                Console.WriteLine("Livro emprestado!");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Livro ja emprestado!");
            }
        }

        public void Devolucao()
        {
            if (!Disponivel)
            {
                Console.Clear();
                Disponivel = true;
                Console.WriteLine("Livro devolvido!");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Livro não foi emprestado!");
            }
        }

        public bool Disponibilidade()
        {
            if (!Disponivel)
            {
                return false;
            }

            return true;
        }

        public override string ToString()
        {
            return Disponivel ? "[ ]" : "[X]";
        }
    }
}
