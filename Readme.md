<div align="center">

# 🍕 Pizza Ordering System – Windows Forms

### A desktop app for customizing pizza orders with live price calculation

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

</div>

A simple desktop application built with **C# and Windows Forms** that lets users customize their pizza, select toppings and crust type, calculate the total price, and confirm their order through an interactive graphical interface.

---

## 📑 Table of Contents

- [Project Overview](#-project-overview)
- [Screenshots](#-screenshots)
- [Features](#-features)
- [Keyboard Navigation](#%EF%B8%8F-keyboard-navigation)
- [Technologies Used](#%EF%B8%8F-technologies-used)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)
- [Project Purpose](#-project-purpose)
- [Author](#-author)

---

## 📌 Project Overview

The Pizza Ordering System provides a simple, user-friendly interface for creating customized pizza orders. Users choose their pizza size, pick a crust type, add multiple toppings, and decide between eating in or taking out.

The application updates the order summary and total price dynamically as the selections change.

---

## 📸 Screenshots

### 🏠 Main Application Interface

The main interface where users customize their pizza and view the order summary.

<p align="center">
  <img src="project-screenshots/Main_Form.png" alt="Main Form" width="60%">
</p>

### 🧾 Ordering Flow

<table>
  <tr>
    <td align="center" width="50%">
      <strong>1. Order Confirmation</strong><br>
      <img src="project-screenshots/Confirm_After_Click_Order_Button.png" alt="Order Confirmation" width="100%"><br>
      <em>A confirmation dialog appears when the user clicks <b>Order Pizza</b>.</em>
    </td>
    <td align="center" width="50%">
      <strong>2. Successful Order</strong><br>
      <img src="project-screenshots/Order_Placed_Successfully.png" alt="Successful Order" width="100%"><br>
      <em>A success message is shown after confirming the order.</em>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <strong>3. Controls Disabled After Ordering</strong><br>
      <img src="project-screenshots/Order_Placed_Disable_Controlls_2.png" alt="Controls Disabled" width="100%"><br>
      <em>Customization controls are disabled to prevent further changes.</em>
    </td>
    <td align="center" width="50%">
      <strong>4. Reset Form</strong><br>
      <img src="project-screenshots/After_Reset_Form.png" alt="Reset Form" width="100%"><br>
      <em>The form returns to its default state for a new order.</em>
    </td>
  </tr>
</table>

---

## ✨ Features

| Feature | Description |
| --- | --- |
| **Pizza Size Selection** | Choose between **Small**, **Medium**, and **Large**. |
| **Crust Type Selection** | Choose between **Thin Crust** and **Thick Crust**. |
| **Toppings Customization** | Add multiple toppings (see list below). |
| **Order Type** | Choose between **Eat In** and **Take Out**. |
| **Dynamic Order Summary** | Automatically displays the selected options. |
| **Price Calculation** | Updates the total price based on the selected options. |
| **Order Confirmation** | Shows a confirmation dialog before placing the order. |
| **Order Management** | Disables customization controls after a successful order. |
| **Reset Functionality** | Resets the form so a new order can be started. |

**Available toppings:** Extra Cheese · Onions · Mushrooms · Olives · Tomatoes · Green Peppers

## ⌨️ Keyboard Navigation

| Key | Action |
| --- | --- |
| `Tab` | Move between controls and option groups |
| `Arrow Keys` | Move between RadioButton options within the same group |
| `Space` | Select or toggle CheckBox and RadioButton options |

---

## 🛠️ Technologies Used

| Technology | Usage |
| --- | --- |
| **C#** | Programming language |
| **Windows Forms (WinForms)** | Desktop user interface |
| **Microsoft Visual Studio** | Development environment |

---

## 🚀 Getting Started

**1. Clone the repository**

```bash
git clone https://github.com/ahmed-aboalazayem/Pizza-Ordering-Project-WinForms.git
```

**2. Open the solution**

Open `Pizza-Project.slnx` in Microsoft Visual Studio.

**3. Build and run**

Build the solution, then press **Ctrl + F5** to run the application.

---

## 📁 Project Structure

```text
Pizza-Project/
│
├── Properties/
│
├── project-screenshots/
│   ├── Main_Form.png
│   ├── Confirm_After_Click_Order_Button.png
│   ├── Order_Placed_Successfully.png
│   ├── Order_Placed_Disable_Controlls_2.png
│   └── After_Reset_Form.png
│
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Program.cs
├── App.config
├── Pizza-Project.csproj
├── Pizza-Project.slnx
└── .gitignore
```

---

## 🎯 Project Purpose

This project was developed as a practical exercise to apply fundamental C# programming concepts and gain hands-on experience with Windows Forms development.

It focuses on:

- Windows Forms controls
- Event handling
- Methods
- Conditional statements
- Basic application logic

---

## 👨‍💻 Author

**Ahmed Aboalazayem**

- GitHub: [@ahmed-aboalazayem](https://github.com/ahmed-aboalazayem)

---

<p align="center">
  ⭐ If you find this project interesting, feel free to explore the repository!
</p>
