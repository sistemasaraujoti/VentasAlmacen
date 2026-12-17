CREATE proc usp_perfil_codigo
as
select  RIGHT(ltrim(rtrim(  isnull(('00'+ CONVERT(char(2), MAX(codperfil+1))),'01'))),2)as codperfil from perfil

GO

