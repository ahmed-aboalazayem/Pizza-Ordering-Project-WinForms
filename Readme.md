# 🍕 Pizza Ordering System - Windows Forms

A simple desktop application built with **C# and Windows Forms** that allows users to customize their pizza, select toppings and crust types, calculate the total price, and confirm their orders through an interactive graphical user interface.

## 📌 Project Overview

The Pizza Ordering System provides a simple and user-friendly interface for creating customized pizza orders. Users can select their preferred pizza size, choose between different crust types, add multiple toppings, and select whether they want to eat in or take out.

The application dynamically updates the order summary and calculates the total price based on the selected options.

## ✨ Features

- **Pizza Size Selection:** Choose between Small, Medium, and Large.
- **Crust Type Selection:** Choose between Thin Crust and Thick Crust.
- **Toppings Customization:** Add multiple toppings to your pizza:
    - Extra Cheese
    - Onions
    - Mushrooms
    - Olives
    - Tomatoes
    - Green Peppers
- **Order Type:** Choose between Eat In and Take Out.
- **Dynamic Order Summary:** Automatically displays the selected options.
- **Price Calculation:** Calculates and updates the total price based on the selected options.
- **Order Confirmation:** Displays a confirmation dialog before placing the order.
- **Order Management:** Disables customization controls after a successful order.
- **Reset Functionality:** Reset the form and start a new order.
- **Keyboard Navigation:** Supports keyboard interaction across form controls:
    - Use `Tab` to navigate between controls and option groups.
    - Use the `Arrow Keys` to navigate between RadioButton options within the same group.
    - Use `Space` to select or toggle CheckBox and RadioButton options.

## 🛠️ Technologies Used

- **Programming Language:** C#
- **Framework:** Windows Forms (WinForms)
- **IDE:** Microsoft Visual Studio

## 📸 Screenshots

### 1. Main Application Interface

The main interface where users can customize their pizza and view the order summary.

![Main Form](project-screenshots/Main_Form.png)

### 2. Order Confirmation

A confirmation dialog appears when the user clicks the Order Pizza button.

![Order Confirmation](project-screenshots/Confirm_After_Click_Order_Button.png)

### 3. Successful Order

A success message is displayed after confirming the order.

![Successful Order](project-screenshots/Order_Placed_Successfully.png)

### 4. Controls Disabled After Ordering

The customization controls are disabled after the order is successfully placed to prevent further modifications.

![Controls Disabled](project-screenshots/Order_Placed_Disable_Controlls_2.png)

### 5. Reset Form

The form returns to its default state, allowing users to create a new order.

![Reset Form](project-screenshots/After_Reset_Form.png)

## 🚀 Getting Started

To run the project locally:

1. Clone the repository:

    ```bash
    git clone https://github.com/ahmed-aboalazayem/Pizza-Ordering-Project-WinForms.git
    ```

2. Open the solution file:

    `Pizza-Project.slnx`

3. Open the project using Microsoft Visual Studio.

4. Build and run the application.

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
│   ├── Order_Placed_Disable_Controlls.png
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

## 🎯 Project Purpose

This project was developed as a practical exercise to apply fundamental C# programming concepts and gain hands-on experience with Windows Forms application development.

It focuses on working with Windows Forms controls, event handling, methods, conditional statements, and basic application logic.

## 👨‍💻 Author

**Ahmed Aboalazayem**

[GitHub Profile](https://github.com/ahmed-aboalazayem)

---

⭐ If you find this project interesting, feel free to explore the repository!
