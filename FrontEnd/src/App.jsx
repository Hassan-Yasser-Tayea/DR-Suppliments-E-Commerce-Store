import React from 'react'
import { createBrowserRouter, RouterProvider, createRoutesFromElements, Route } from 'react-router-dom';

import Navbar from './components/Navbar/Navbar'
import Home from './Pages/Home'
import AboutPage from './Pages/AboutPage'
import Shop from './Pages/Shop'
import Login from './Pages/LoginPage'
import Register from './Pages/RegisterPage'
import ContactPage from './Pages/ContactPage'
import ProductDetails from './components/Products/ProductDetails'
import RootLayout from './components/layout/RootLayout'
import UserAccount from './Pages/UserAccount';
import ShoppingCart from './components/ShoppingCart';
import CategoryLayout from './components/layout/CategoryLayout';
import ShopCategories from './components/Category/ShopCategories';
import VitaminsCategory from './components/Category/FatBurners';
import FatBurners from './components/Category/FatBurners';
import P from './components/Category/ProteinsCategory';
import AminoAcids from './components/Category/AminoAcids';
import DashboardCard from './components/DashboardCard ';
import Orders from './components/Orders';
import ProductsDataDash from './components/ProductsDataDash';
import CustomersDataDash from './components/CustomersDataDash';
import OrderList from './components/OrderList';
import CreateAccount from './components/CreateAccount';
const App = () => {
  const router = createBrowserRouter(
    createRoutesFromElements(
      <Route path="/" element={<RootLayout />}>
        <Route index element={<Home />} />
        <Route path="shop" element={<Shop />} />
        <Route path="about" element={<AboutPage />} />
        <Route path="contact" element={<ContactPage />} />
        <Route path="login" element={<Login />} />
        <Route path="register" element={<Register />} />
        <Route path="product/:id" element={<ProductDetails />} />
        <Route path='cart' element={<ShoppingCart/>} />
        <Route path='account' element={<UserAccount/>} />
        <Route path='categories' element={<CategoryLayout/>}>
            <Route index element={<ShopCategories/>}/>
            <Route path='proteins' element={<P/>}/>
            <Route path='vitamins' element={<VitaminsCategory/>}/>
            <Route path='Amino-Acids' element={<AminoAcids/>}/>
            <Route path='Fat-Burners' element={<FatBurners/>}/>
        </Route>
        <Route path="dashboard" element={<DashboardCard/>}>
            <Route path="orders" element={<Orders/>}/>
            <Route path="products" element={<ProductsDataDash/>}/>
            <Route path="customers" element={<CustomersDataDash/>}/>
        </Route>
        <Route path='create-account' element={<CreateAccount/>}/>
      </Route>
    )
  );

  return (
    <div>
      <RouterProvider router={router} />
    </div>
  )
}

export default App;
