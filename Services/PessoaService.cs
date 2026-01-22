using CadastroBasico.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroBasico.Services
{
    public class PessoaService
    {
        private readonly List<Pessoa> _pessoas = new();

        private int _proximoId = 1;

        public Pessoa Cadastrar(string nome, int idade, string cpf)
        {
            if (string.IsNullOrEmpty(nome))
                throw new Exception("Nome é obrigatório.");

            if (idade <= 0)
                throw new Exception("Idade é obrigatório ser maior que zero.");

            if (string.IsNullOrEmpty(cpf))
                throw new Exception("CPF é obrigatório.");

            bool cpfJaExiste = _pessoas.Any(p => p.Cpf == cpf);

            if (cpfJaExiste)
                throw new Exception("Já existe uma pessoa cadastrada com esse CPF.");

            var pessoa = new Pessoa
            {
                Id = _proximoId++,
                Nome = nome.Trim(),
                Idade = idade,
                Cpf = cpf.Trim()
            };

            _pessoas.Add(pessoa);

            return pessoa;
        }

        public void Excluir(int Id)
        {
            Pessoa? pessoa = _pessoas.FirstOrDefault(p => p.Id == Id);

            if (pessoa == null)
                throw new Exception("Pessoa não encontrada.");

            _pessoas.Remove(pessoa);
        }

        public Pessoa Editar(int id, string novoNome, int novaIdade, string novoCpf)
        {
            if(string.IsNullOrEmpty(novoNome))
                 throw new Exception("Nome é obrigatório.");

            if (novaIdade <= 0)
                throw new Exception("Idade é obrigatório ser maior que zero.");

            if (string.IsNullOrEmpty(novoCpf))
                throw new Exception("CPF é obrigatório.");

            Pessoa? pessoa = _pessoas.FirstOrDefault(p => p.Id == id);
            if (pessoa == null)
                throw new Exception("Pessoa não encontrada.");

            bool cpfJaExisteEmOutraPessoa = _pessoas.Any(p => p.Cpf == novoCpf && p.Id != id);
            if (cpfJaExisteEmOutraPessoa)
                throw new Exception("Já existe outra pessoa cadastrada com esse CPF.");

            pessoa.Nome = novoNome.Trim();
            pessoa.Idade = novaIdade;
            pessoa.Cpf = novoCpf.Trim();

            return pessoa;
        }

        public Pessoa BuscarPorId(int id)
        {
            Pessoa? pessoa = _pessoas.FirstOrDefault(p => p.Id == id);
            if (pessoa == null)
                throw new Exception("Pessoa não encontrada.");

            return pessoa;
        }

        public List<Pessoa> Listar()
        {
            return _pessoas;
        }

    }
}
