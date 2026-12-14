CREATE PROCEDURE [dbo].[spShorts_GetAll]
	
AS
begin
	select [Id], [Title], [Description], [Hashtags], VideoFileUrl, [ImageFileUrl]
	from dbo.Shorts;
end
