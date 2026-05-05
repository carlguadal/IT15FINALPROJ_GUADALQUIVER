# Logo Update Instructions

## ✅ Code Changes Complete

I've updated all the code to use your custom SYNCHRONO logo image instead of the icon. The logo will now appear in:

1. ✅ Landing page navbar
2. ✅ Landing page footer
3. ✅ Login page
4. ✅ Register page
5. ✅ Dashboard sidebar (all authenticated pages)

## 📋 Next Steps - Add Your Logo File

### Step 1: Remove White Background from Your Logo

Since I cannot edit images directly, you need to remove the white background yourself. Here are the easiest methods:

#### **Option A: remove.bg (Fastest - Recommended)**
1. Go to https://www.remove.bg/
2. Click "Upload Image"
3. Select your SYNCHRONO logo image
4. Wait 5 seconds for automatic background removal
5. Click "Download" to get the PNG with transparent background

#### **Option B: Photopea (Free Photoshop Alternative)**
1. Go to https://www.photopea.com/
2. Click "File" > "Open" and select your logo
3. Select the "Magic Wand Tool" (W key)
4. Click on the white background
5. Press "Delete" key to remove it
6. Click "File" > "Export As" > "PNG"
7. Make sure "Transparency" is checked
8. Click "Save"

#### **Option C: Canva (If you have an account)**
1. Go to https://www.canva.com/
2. Upload your logo image
3. Click "Edit photo" > "Background Remover"
4. Download as PNG

### Step 2: Save the Logo File

After removing the background:

1. **Save the file as**: `synchrono-logo.png`
2. **Place it in**: `IT15_FinalProj/wwwroot/images/`
3. **File path should be**: `IT15_FinalProj/wwwroot/images/synchrono-logo.png`

### Step 3: Restart Your Application

1. Stop the application (if running)
2. Start the application again
3. The logo should now appear everywhere!

## 📐 Logo Specifications

### Recommended Sizes:
- **Main Logo**: 400x400px or larger (PNG with transparent background)
- **File Format**: PNG (supports transparency)
- **File Size**: Keep under 500KB for fast loading

### Where the Logo Appears:

| Location | Size Used | Notes |
|----------|-----------|-------|
| Landing Page Navbar | 50px height | Auto width |
| Landing Page Footer | 60px height | Auto width |
| Login/Register Page | 120px width | Auto height |
| Dashboard Sidebar | 45px height | Max 180px width |

## 🎨 Logo Styling Applied

The CSS automatically handles:
- ✅ Transparent background support
- ✅ Proper sizing for each location
- ✅ Responsive scaling
- ✅ Object-fit: contain (maintains aspect ratio)
- ✅ Centered alignment

## 🔍 Troubleshooting

### Logo not showing?
1. **Check file path**: Make sure the file is at `IT15_FinalProj/wwwroot/images/synchrono-logo.png`
2. **Check file name**: Must be exactly `synchrono-logo.png` (lowercase, with hyphen)
3. **Clear browser cache**: Press Ctrl+F5 to hard refresh
4. **Restart application**: Stop and start the app again

### Logo has white background?
- The PNG file still has a white background
- Use one of the tools above to remove it
- Make sure you download as PNG (not JPG)

### Logo is too big/small?
The CSS automatically sizes it, but if you want to adjust:
- Edit `IT15_FinalProj/wwwroot/css/prms.css` for auth pages and sidebar
- Edit `IT15_FinalProj/wwwroot/css/landing.css` for landing page
- Look for `.auth-logo-img`, `.sidebar-logo-img`, `.brand-logo-img`, `.footer-logo-img`

## 📝 Alternative: Use Your Current Logo As-Is

If you want to use the logo with the white background temporarily:

1. Save your current logo as `synchrono-logo.png`
2. Place it in `IT15_FinalProj/wwwroot/images/`
3. The white background will show, but the logo will still work

You can always replace it later with a transparent version.

## ✨ What Changed in the Code

### Files Modified:
1. `IT15_FinalProj/Views/Home/Index.cshtml` - Landing page navbar and footer
2. `IT15_FinalProj/Views/Auth/Login.cshtml` - Login page logo
3. `IT15_FinalProj/Views/Auth/Register.cshtml` - Register page logo
4. `IT15_FinalProj/Views/Shared/_Layout.cshtml` - Dashboard sidebar logo
5. `IT15_FinalProj/wwwroot/css/prms.css` - Auth and sidebar logo styles
6. `IT15_FinalProj/wwwroot/css/landing.css` - Landing page logo styles

### Old Code (Icon):
```html
<div class="brand-icon"><i class="fas fa-layer-group"></i></div>
<div class="brand-text">
  <span class="brand-name">SYNCHRONO</span>
  <span class="brand-sub">PRMS</span>
</div>
```

### New Code (Image):
```html
<img src="~/images/synchrono-logo.png" alt="SYNCHRONO Logo" class="brand-logo-img" />
```

## 🎯 Summary

**What you need to do:**
1. Remove white background from your logo using remove.bg or Photopea
2. Save as `synchrono-logo.png`
3. Place in `IT15_FinalProj/wwwroot/images/` folder
4. Restart your application

**What I've done:**
- ✅ Updated all 5 locations to use image logo
- ✅ Added CSS styling for proper sizing
- ✅ Made it responsive
- ✅ Ensured transparent background support

Once you add the logo file, it will automatically appear everywhere in your application!

## Date Updated
April 30, 2026
