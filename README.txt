SpareTrack - Spare Parts Inventory Management
=============================================
1. Open SpareTrack.slnx (or SpareTrack.vbproj) in Visual Studio 2022 and press F5.
2. On first run the app creates the database by itself:
      Documents\SpareTrack\SpareParts.accdb
   (all tables are created automatically - nothing to set up by hand).
3. Needs the Microsoft Access Database Engine (ACE OLEDB 12.0+) installed.
   If you get "provider is not registered", install the Access Database Engine
   redistributable with the SAME bitness (32/64-bit) as the app / your Office.

Start screen: MainForm (dashboard) -> Parts, Sales, Purchases, Suppliers,
Customers, Adjustments, Reports, Low Stock.

Workflow
  Parts       add / edit / delete / search the catalog (click a row to edit it)
  Purchases   stock in from a supplier (increases stock)
  Sales       build a cart, complete the sale (reduces stock), print receipt
  Adjustments damage, loss, recounts (every change is logged)
  Reports     low stock, valuation, sales + profit, top sellers, movements (CSV export)

Stock is only ever changed by Purchases, Sales and Adjustments, so the
Stock Movements report always explains the current quantity.
To start fresh, close the app and delete the SpareParts.accdb file.
