namespace PautaKanbanTp5.Model;

public class ErroNegocio : Exception
{
    public ErroNegocio(string mensagem) : base(mensagem) { }
}

public class PrazoInvalido : ErroNegocio
{
    public PrazoInvalido() : base("O prazo não pode ser anterior à data atual.") { }
}

public class TarefaNaoEncontrada : ErroNegocio
{
    public TarefaNaoEncontrada() : base("Tarefa não encontrada.") { }
}

public class UsuarioNaoEncontrado : ErroNegocio
{
    public UsuarioNaoEncontrado() : base("Usuário não encontrado.") { }
}

public class NomeUsuarioInvalido : ErroNegocio
{
    public NomeUsuarioInvalido() : base("Informe o nome do usuário.") { }
}