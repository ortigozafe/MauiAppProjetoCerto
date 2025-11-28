using SQLite;
using System;

namespace MauiAppProjetoCerto.Models
{
    public class Usuario
    {
        string _nome;
        string _email;
        string _senha;

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nome
        {
            get => _nome;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Por favor, preencha o nome");
                }
                _nome = value;
            }
        }

        public DateTime DataNascimento { get; set; }

        [Unique]
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Por favor, preencha o e-mail");
                }
                _email = value;
            }
        }

        public string Senha
        {
            get => _senha;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Por favor, preencha a senha");
                }
                _senha = value;
            }
        }
    }
}