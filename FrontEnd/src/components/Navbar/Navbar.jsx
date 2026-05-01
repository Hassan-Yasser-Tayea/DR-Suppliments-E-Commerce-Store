
import React from 'react'
import { FaCaretDown, FaCartShopping } from 'react-icons/fa6'
import { IoMdSearch } from 'react-icons/io'
import DarkMode from './DarkMode'
import { NavLink } from 'react-router-dom'
import { useEffect } from 'react'
import { HeartIcon } from '@heroicons/react/24/outline';
import { useNavigate } from 'react-router-dom';
import AdminDashboard from './../DashboardCard ';

const Logout = () => {
 
      localStorage.clear();
      window.location.href = '/'; 
}
const MenuLinks = [
  {
    id: 1,
    name: "Home",
    link: "/",
  },
  {
    id: 2,
    name: "Shop",
    link: "/shop",
  },
  {
    id: 3,
    name: "About",
    link: "/about",
  },
  {
    id: 4,
    name: "Contact Us",
    link: "/contact",
  }
]
const Navbar = () => {

  useEffect(() => {
  {
    if(localStorage.getItem("Role") === '"Customer"' || localStorage.getItem("Role") === '"Admin"' )
      {
        document.getElementById("logout").style.display = 'block';
        document.getElementById("account").style.display = 'block';
        document.getElementById("login").style.display = 'none';

        if(localStorage.getItem("Role") ==='"Admin"'){
            console.log("You Are Admin")
            document.getElementById("AdminDashboard").style.display='block';
            document.getElementById("ShoppingCart").style.display='none';

        }else {
          console.log("Are You Admin?")
        }
      }
      
  }});
   const navigate = useNavigate()
  return (
   
    <div className="bg-white dark:bg-gray-900
    dark:text-white duration-relative z-40">
      <div className='py-4'>
           <div className='container flex justify-between items-center'>
              <div className='flex items-center gap-4'>
                <a href="#"
                    className="text-primary
                    font-semibold tracking-widest
                    text-2xl uppercase sm:text-3xl
                    "
                ><img src='DoctorySubliment.jpg'   className="h-12 w-auto object-contain rounded-md"/></a>
                <div className='hidden lg:block'>
                      <ul className='flex items-center gap-4'>
                        {
                          MenuLinks.map((data,index) => (
                          <NavLink to={data.link} key={index} className="inline-block px-4 font-semibold
                          text-gray-500 hover:text-red 
                          dark:hover:text-red duration-20"> 
                                    {data.name}                             
                            </NavLink>
                          ))
                        }
                     
                      </ul>  
                </div>
            </div>
            <div className="flex justify-between items-center gap-4">
              <div className=" relative group hidden sm:block  ">
                <input type='text'
                        placeholder='search'
                        className="search-bar "
                />
                
       <IoMdSearch className="text-xl group-hover:text-primary text-gray-600 dark:text-gray-400 absolute top-1/2 -translate-y-1/2 right-3 hidden" />
              </div>
              <button className='relative p-3' onClick={() => navigate('/cart')}  id='ShoppingCart'>
                  <FaCartShopping className='text-xl text-gray-600 dark:text-gray-400'/>
                  <div className="w-4 h-4 bg-red-500 text-white
                                 rounded-full absolute top-0 right-0
                                  flex items-center justify-center text-xs">
                     0
                  </div>
              </button>
              <NavLink to='/dashboard' style={{display:'none',color:'blue'}} id='AdminDashboard'>
              AdminDashboard
              </NavLink>
              <div className='login'>
                <NavLink to='/login' id='login'>
                Login
                </NavLink>
                <NavLink to='/' id='logout' onClick={Logout} style={{display: 'none',color:'red'}}>
                Log out
                </NavLink>
              </div>
              <div>
                  <NavLink to='/account' id='account' style={{display: 'none',color:'blue'}}>
               Hi {localStorage.getItem("UserName")}
                <NavLink to ='/wishlist' style={{display:'inline-block', marginLeft:'10px'}}>
                </NavLink>   
                
                </NavLink>          
                </div>
               
            

            </div>
         
           </div>
        </div>
    </div>
  )
}

export default Navbar
