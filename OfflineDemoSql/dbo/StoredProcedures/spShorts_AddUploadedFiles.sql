CREATE PROCEDURE [dbo].[spShorts_AddUploadedFiles]
	@id int,
	@videoFileUrl nvarchar(1024),
	@imageFileUrl nvarchar(1024)
AS
begin
	update dbo.Shorts
	set VideoFileUrl = @videoFileUrl, ImageFileUrl = @imageFileUrl, IsUploaded = 1
	where Id = @id;
end
