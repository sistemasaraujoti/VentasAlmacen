create proc usp_menu_listaPadre_local
@codlocal char(2)
as
select codmenu,nombremenu,nivel,isnull(url,'')as url, codlocal from menu 
where nivel='1' and codlocal=@codlocal order by codmenu

GO

