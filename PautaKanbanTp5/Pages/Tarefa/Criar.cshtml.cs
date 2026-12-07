using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PautaKanbanTp5.Model;
using PautaKanbanTp5.Services;

namespace PautaKanbanTp5.Pages.Tarefa;

public class CriarModel : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public List<Model.Usuario> Usuarios { get; set; } = new();
    
    private readonly PautaService _pautaService;
    private readonly UsuarioService _usuarioService;
    
    public CriarModel(PautaService pautaService, UsuarioService usuarioService)
    {
        _pautaService = pautaService;
        _usuarioService = usuarioService;
    }
    
    public async Task OnGetAsync()
    {
        Usuarios = await _usuarioService.ListarUsuariosAsync();
        Input.PrazoEntrega = DateTime.Now;
    }
    
    public class InputModel
    {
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            Usuarios = await _usuarioService.ListarUsuariosAsync();
            return Page();
        }

        try
        {
            await _pautaService.CriarTarefaAsync(
                Input.Titulo, Input.Cliente, Input.Briefing ?? "", Input.PrazoEntrega, Input.Prioridade,
                Input.ResponsavelId);
        }
        catch (PrazoInvalido ex)
        {
            ModelState.AddModelError("Input.PrazoEntrega", ex.Message);
            Usuarios = await _usuarioService.ListarUsuariosAsync();
            return Page();
        }

        TempData["Mensagem"] = "Tarefa criada com sucesso!";
        TempData["MensagemTipo"] = "success";
        return RedirectToPage("/Index");
    }
}