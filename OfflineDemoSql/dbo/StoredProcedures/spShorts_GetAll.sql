CREATE PROCEDURE [dbo].[spShorts_GetAll]
	
AS
begin
	select [Id], [Title], [Description], [Hashtags], VideoFileUrl, [ImageFileUrl], [IsUploaded]
	from dbo.Shorts;
end
