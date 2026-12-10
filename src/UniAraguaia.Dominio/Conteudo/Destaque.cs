namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um cartão do carrossel "Viva a UniAraguaia".</summary>
public sealed record Destaque(string Imagem, string Etiqueta, string Titulo, string Texto, Link Acao);
