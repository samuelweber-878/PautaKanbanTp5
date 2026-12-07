using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Model;
using PautaKanbanTp5.Services;

namespace PautaKanbanTp5.Pages.Tarefa;

public class EditarModel : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public List<Model.Usuario> Usuarios { get; set; } = new();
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
    
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Model.Tarefa? tarefa = await _pautaService.BuscarTarefaAsync(id);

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
        
        Usuarios = await _usuarioService.ListarUsuariosAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Usuarios = await _usuarioService.ListarUsuariosAsync();
            return Page();
        }

        try
        {
            await _pautaService.EditarTarefaAsync(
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
            Usuarios = await _usuarioService.ListarUsuariosAsync();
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