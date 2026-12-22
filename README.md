## Recipe Writer

A C# WinForms desktop application for managing recipes, organizing ingredients and planning weekly meals.  
Data storage is powered by a local SQLite database. 

[![Release](https://img.shields.io/badge/release-stable-79BB83)](https://github.com/laurentbarraud/Recipe-Writer/releases/latest)
[![Latest Release Downloads](https://img.shields.io/github/downloads/laurentbarraud/Recipe-Writer/latest/total?color=88aacc&style=flat)](https://github.com/laurentbarraud/Recipe-Writer/releases/latest)

<p align="center">
<img src="https://raw.githubusercontent.com/laurentbarraud/Recipe-Writer/refs/heads/master/Recipe-Writer/Recipe-Writer/doc/recipe-writer-screenshot.jpg" width="500" alt="Screenshot of the main form">
</p>

Start by typing keywords above to search titles. 

<p align="center">
<img src="https://raw.githubusercontent.com/laurentbarraud/Recipe-Writer/refs/heads/master/Recipe-Writer/Recipe-Writer/doc/recipe-writer-inventory-screenshot.jpg" width="500" alt="Screenshot of the inventory showing ingredient management tabs">
</p>

Developed as a school project for the final examination of the Computer Specialist diploma in Switzerland.

### Features
- 🔍 Search recipes by keywords based on title  
- 🥕 Search by ingredients (up to 3 different)
- ⭐ Rate each recipe from 1 to 3 stars
- 🏷️ Display budget-friendly recipes and apply a filter in search  
- ⚖️ Automatic adjustment of ingredient quantities according to the number of servings
- 🍯 Jar icon indicates whether all ingredients are available for the currently displayed recipe 
- 🧊 Ingredient inventory sorted by type in different tabs  
- 🔎 Zoom on instructions text by holding Ctrl or Shift while hovering
-  📅 Weekly meal planner, with drag and drop to assign meals to a day
- 🥣 When a planned meal has been cooked, a "Prepared" button lets you deduct each used ingredient quantities from the inventory  
- 📝 Add your own recipes with your illustration and instructions
- 🍄 Add your own custom ingredients
- 🌐 Localized in French, Spanish and English.
  
### How to Run

- Click on the green Code button of this page and copy the .git link
- Open Visual Studio 2026
- Click on Clone a repository
- Paste the .git link into repository location and click on Clone button
- Once the project is loaded, switch the build configuration to Release in the top toolbar
- Build the project with Ctrl+B
- Run it.

### Download

Go to the [Releases](https://github.com/laurentbarraud/Recipe-Writer/releases/) section to download a packaged setup. Recommended if you prefer testing without installing Visual Studio.

If you find this project useful or inspiring, feel free to drop a star — it’s always appreciated.
