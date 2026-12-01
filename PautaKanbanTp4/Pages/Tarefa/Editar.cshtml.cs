using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp4.Services;
using PautaKanbanTp4.Model;

namespace PautaKanbanTp4.Pages.Tarefa;

public class EditarModel : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public List<Model.Usuario> Usuarios => _usuarioService.ListarUsuarios();
    private readonly PautaService _pautaService;
    private readonly UsuarioService _usuarioService;
    
    public EditarModel(PautaService pautaService, UsuarioService usuarioService)
    {
        _pautaService = pautaService;
        _usuarioService = usuarioService;
    }
    
    public class InputModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o título.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = "";

        [Required(ErrorMessage = "Informe o cliente.")]
        [Display(Name = "Cliente")]
        public string Cliente { get; set; } = "";

        [Display(Name = "Briefing")]
        public string? Briefing { get; set; }

        [Required(ErrorMessage = "Informe o prazo de entrega.")]
        [DataType(DataType.Date)]
        [Display(Name = "Prazo de entrega")]
        public DateTime PrazoEntrega { get; set; }
        
        [Display(Name = "Prioridade")]
        public PrioridadeTarefa? Prioridade  { get; set; }
        
        [Display(Name = "Responsável")] 
        public int? ResponsavelId  { get; set; }
    }
    
    public IActionResult OnGet(int id)
    {
        Model.Tarefa? tarefa = _pautaService.BuscarTarefa(id);

        if (tarefa == null)
        {
            return RedirectToPage("/Index");
        }
        Input.Id = tarefa.Id;
        Input.Titulo = tarefa.Titulo;
        Input.Cliente = tarefa.Cliente;
        Input.Briefing = tarefa.Briefing;
        Input.PrazoEntrega = tarefa.PrazoEntrega;
        Input.Prioridade = tarefa.Prioridade;
        Input.ResponsavelId = tarefa.ResponsavelId;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            _pautaService.EditarTarefa(
                Input.Id, Input.Titulo, Input.Cliente,
                Input.Briefing ?? "", Input.PrazoEntrega,
                Input.Prioridade, Input.ResponsavelId);
            TempData["Mensagem"] = "Tarefa atualizada.";
            TempData["MensagemTipo"] = "success";
            return RedirectToPage("/Tarefa/Detalhes", new { id = Input.Id });
        }
        catch (PrazoInvalido ex)
        {
            ModelState.AddModelError("Input.PrazoEntrega", ex.Message);
            return Page();
        }
        catch (TarefaNaoEncontrada ex)
        {
            TempData["Mensagem"] = ex.Message;
            TempData["MensagemTipo"] = "danger";
            return RedirectToPage("/Index");
        }
    }
}