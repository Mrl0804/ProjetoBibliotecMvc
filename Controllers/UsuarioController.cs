
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoBibliotecMVC.Data;
using ProjetoBibliotecMVC.Models;
using ProjetoBibliotecMVC.ViewModels;
namespace ProjetoBibliotecMVC.Controllers;

[Authorize(Roles = "admnistrador")]
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;

        //Permite acessar as informações do ambiente da aplicação, como o caminho da pasta wwwroot
        private readonly IWebHostEnvironment _environment;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(
        AppDbContext  context,
        IWebHostEnvironment environment,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    // carrega os cursos cadastrados no banco de dados
    //ViewBag -> utiliza tipagem dinãmica, permitindo criar e acessar as propiedades sem precisar realizar uma conversão de dados
    private async Task CarregarCursos()
    {
        ViewBag.Cursos = await _context.Curso
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }
    
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        //carrega os cursos cadastrados
        await CarregarCursos();

        //retorna a view com uma viewmodel vazia
        return View(new CadastrarUsuarioViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if(model.TipoUsuario != "Aluno" && model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de Usuario Inválido.");
        }

        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

        if (emailExiste)
        {
            ModelState.AddModelError("Email", "Este email já está cadastrado.");
        }

        if (model.TipoUsuario == "Aluno")
        {
            if(string.IsNullOrWhiteSpace(model.Matricula))
            {
                ModelState.AddModelError("Matricula", "Informe a matricula.");
            }
            else
            {
                bool matriculaExiste = await _context.Aluno.AnyAsync(a => a.Matricula == model.Matricula);

                if (matriculaExiste)
                {
                    ModelState.AddModelError("Matricula", "Esta matricula já está cadastrada");
                }
            }
        }

        if (!model.DataNascimento.HasValue)
        {
            ModelState.AddModelError("DataNascimento", "Informe a data de nascimento.");
        }

        else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError("DataNascimento", "Data de nascimento inválida");
        }

        bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso);

        if (!cursoExiste)
        {
            ModelState.AddModelError("IdCurso", "Selecione um curso Válido.");  
        }

    }
    }