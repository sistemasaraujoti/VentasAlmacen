create proc usp_categorias_codigo
as
select  RIGHT(ltrim(rtrim(  isnull(('000'+ CONVERT(char(3), MAX(codcategoria+1))),'001'))),3)as codcategoria from categorias

GO

