# Partial Update Examples for PUT /api/articles/{id}

## 🎯 Overview
The `PUT /api/articles/{id}` endpoint now supports **partial updates**. You only need to provide the fields you want to change.

## 📋 Update Rules

### **Title & Content (Text Fields)**
- **If provided and not empty** → Updates the field
- **If null or empty** → Keeps the existing database value
- **Logic**: `article.Title = !string.IsNullOrWhiteSpace(request.Title) ? request.Title : article.Title;`

### **Image Field**
- **If new image uploaded** → Validates, uploads to Cloudinary, deletes old image
- **If null or empty** → Keeps existing image URL and PublicId
- **Logic**: Only processes image update when `request.Image != null && request.Image.Length > 0`

## 🧪 Test Scenarios in Swagger

### **Scenario 1: Update Only Title**
```
PUT /api/articles/1
{
  "Title": "Updated Title Only",
  "Content": "",
  "Image": <no file>
}
```
**Result:**
- Title → Changed to "Updated Title Only"
- Content → Unchanged (keeps existing value)
- Image → Unchanged (keeps existing URL)

---

### **Scenario 2: Update Only Content**
```
PUT /api/articles/1
{
  "Title": "",
  "Content": "This is the new content",
  "Image": <no file>
}
```
**Result:**
- Title → Unchanged (keeps existing value)
- Content → Changed to "This is the new content"
- Image → Unchanged (keeps existing URL)

---

### **Scenario 3: Update Only Image**
```
PUT /api/articles/1
{
  "Title": "",
  "Content": "",
  "Image": <upload new-image.jpg>
}
```
**Result:**
- Title → Unchanged (keeps existing value)
- Content → Unchanged (keeps existing value)
- Image → Changed to new Cloudinary URL
- **Old image deleted from Cloudinary**

---

### **Scenario 4: Update Title + Content (No Image)**
```
PUT /api/articles/1
{
  "Title": "New Title",
  "Content": "New Content",
  "Image": <no file>
}
```
**Result:**
- Title → Changed to "New Title"
- Content → Changed to "New Content"
- Image → Unchanged (keeps existing URL)

---

### **Scenario 5: Update Everything**
```
PUT /api/articles/1
{
  "Title": "Completely New Title",
  "Content": "Completely New Content",
  "Image": <upload updated-image.png>
}
```
**Result:**
- Title → Changed to "Completely New Title"
- Content → Changed to "Completely New Content"
- Image → Changed to new Cloudinary URL
- **Old image deleted from Cloudinary**

---

## 🔍 Validation

Even with partial updates, validation still applies:

### **When Image IS Provided:**
- ✅ Must be a valid image file
- ✅ File size ≤ 5MB
- ✅ Extension: `.jpg`, `.jpeg`, `.png`, `.webp`
- ✅ Content type: Must start with `image/`
- ✅ Specific content types: `image/jpeg`, `image/jpg`, `image/png`, `image/webp`

### **When Title IS Provided:**
- ✅ Max length: 500 characters

### **No Minimum Required:**
- ✅ You can update 0, 1, 2, or all 3 fields
- ✅ At least one field should be provided for the update to make sense

## 💡 Best Practices

1. **Update only what changed** - Send only the fields that need updating
2. **Empty string vs null** - Both are treated as "don't update this field"
3. **Image uploads** - Only upload when you actually want to change the image
4. **Storage efficiency** - Old images are automatically deleted from Cloudinary

## ⚠️ Important Notes

### **Cloudinary Cleanup:**
- Old images are **only deleted** when a NEW image is uploaded
- If you update Title/Content without uploading a new image, the old image stays in Cloudinary (correct behavior)
- This prevents accidentally deleting images that are still in use

### **Empty vs Null:**
Both empty strings and null values are treated as "keep existing value":
- `Title: ""` → Keep old title
- `Title: null` → Keep old title
- `Title: "New Title"` → Update to "New Title"

### **Validation:**
- Image validation **only runs** if an image is actually uploaded
- No unnecessary validation for fields you're not updating

---

## 🎬 Swagger UI Workflow

1. Run the application
2. Navigate to Swagger UI (automatically opens at root)
3. Expand `PUT /api/articles/{id}`
4. Click "Try it out"
5. Enter the article ID
6. Fill in **only the fields you want to change**
7. Leave other fields empty
8. Click "Execute"
9. Review the response showing the complete updated article
