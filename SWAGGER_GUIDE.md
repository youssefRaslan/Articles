# Articles API - Swagger Configuration

## 🚀 How to Use

### Launch the Application
When you run the application (`F5` or `dotnet run`), your browser will automatically open to **Swagger UI** at the root URL:
- **HTTPS**: https://localhost:7253/
- **HTTP**: http://localhost:5284/

### 📋 Available Endpoints

#### 1. GET /api/articles
Returns a list of all articles ordered by creation date (newest first).

#### 2. GET /api/articles/{id}
Returns a specific article by ID.

#### 3. POST /api/articles
Creates a new article with image upload.

**How to test in Swagger UI:**
1. Click on the `POST /api/articles` endpoint
2. Click "Try it out"
3. Fill in the form fields:
   - **Title**: Enter article title
   - **Content**: Enter article content
   - **Image**: Click "Choose File" and select an image (.jpg, .jpeg, .png, .gif, .webp)
4. Click "Execute"

#### 4. PUT /api/articles/{id}
Updates an existing article with **partial update support**.

**How to test in Swagger UI:**
1. Click on the `PUT /api/articles/{id}` endpoint
2. Click "Try it out"
3. Enter the article **ID** in the path parameter
4. Fill in **only the fields you want to update**:
   - **Title** (optional): Leave empty to keep existing title, or provide new title
   - **Content** (optional): Leave empty to keep existing content, or provide new content
   - **Image** (optional): Upload a new image only if you want to replace the old one
5. Click "Execute"

**Partial Update Examples:**
- Update only title: Provide `Title`, leave `Content` and `Image` empty
- Update only content: Provide `Content`, leave `Title` and `Image` empty
- Update only image: Upload `Image`, leave `Title` and `Content` empty
- Update everything: Provide all three fields

**Note**: When you upload a new image, the old image is automatically deleted from Cloudinary to save storage space.

#### 5. DELETE /api/articles/{id}
Deletes an article by ID and removes the associated image file.

**How to test in Swagger UI:**
1. Click on the `DELETE /api/articles/{id}` endpoint
2. Click "Try it out"
3. Enter the article **ID** in the path parameter
4. Click "Execute"
5. Returns **204 No Content** on successful deletion

**Note**: The associated image file is automatically deleted from the server when the article is deleted.

### ✨ Swagger Features Enabled

✅ **Multipart/Form-Data Support**: Both `POST` and `PUT` endpoints use `[Consumes("multipart/form-data")]` attribute, allowing Swagger UI to display file upload buttons.

✅ **Default Launch Page**: Swagger UI is configured as the root page (`RoutePrefix = string.Empty`).

✅ **Interactive Testing**: All endpoints can be tested directly from the browser.

✅ **Proper HTTP Status Codes**: Each endpoint documents its response codes (200, 201, 204, 400, 404, 409, 500).

✅ **Optional File Uploads**: The PUT endpoint supports optional image updates - upload only if you want to change the image.

✅ **Partial Updates**: The PUT endpoint supports partial updates - only provide the fields you want to change.

### 📝 Notes

- The API accepts image files up to **5MB** in size
- Allowed image extensions: `.jpg`, `.jpeg`, `.png`, `.webp`
- Allowed content types: `image/jpeg`, `image/jpg`, `image/png`, `image/webp`
- **Images are stored in Cloudinary** (cloud-based image management)
- Image URLs are returned as secure Cloudinary URLs (e.g., `https://res.cloudinary.com/...`)
- **Update Endpoint**: When updating an article with a new image, the old image is automatically deleted from Cloudinary
- **Update Endpoint**: All fields (Title, Content, Image) are optional - only provide the fields you want to update
- **Update Endpoint**: If a field is not provided or is empty, the existing value is retained
- **Delete Endpoint**: When deleting an article, the associated image is automatically removed from Cloudinary to prevent orphaned files
- All image uploads are validated for both file extension and content type

### 🔧 Configuration

The Swagger configuration in `Program.cs`:
- Enabled in all environments (you can restrict to Development if needed)
- Custom document title: "Articles API Documentation"
- Swagger endpoint: `/swagger/v1/swagger.json`
- UI endpoint: `/` (root)
