import React, { useState } from "react";
import Register from './RegisterPage';
import { NavLink } from "react-router-dom";
import { useEffect } from "react";
const LoginTest = async () => {
  try {
    const email = document.getElementById('email').value;
    const password = document.getElementById('password').value;

    const response = await fetch('https://localhost:7087/api/Login/login', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Accept': '*/*'
      },
      body: JSON.stringify({ email, password })
    });

    const result = await response.json();

    if (result.success) {
      console.log(JSON.stringify(result));
      localStorage.setItem('Role', JSON.stringify(result.userRole)); 
      localStorage.setItem('Email',email)
      localStorage.setItem('Password',password)
      localStorage.setItem('UserName',result.userName)
      localStorage.setItem('UserId',result.userID)
      window.location.href = '/';
    } else {
       alert("Invalid email or password");
    }
  } catch (error) {
      alert('Error:', error);
  }
};

const Login = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const handleSubmit = (e) => {
    e.preventDefault();
    console.log("Email:", email);
    console.log("Password:", password);
  };
  return (
    <section className="min-h-screen flex items-center justify-center bg-gray-100 dark:bg-gray-900 px-4">
      <div className="w-full max-w-md bg-white dark:bg-gray-800 rounded-lg shadow-lg p-8">
        <h2 className="text-2xl font-bold text-center text-gray-800 dark:text-white mb-6">
          Login
        </h2>

        <form onSubmit={handleSubmit}>
          <div className="mb-4">
            <label className="block text-gray-700 dark:text-gray-300 mb-2">Email</label>
            <input
            id="email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              placeholder="you@example.com"
              className="w-full px-4 py-2 rounded border focus:outline-none focus:ring-2 focus:ring-primary dark:bg-gray-700 dark:text-white"
            />
          </div>

          <div className="mb-4">
            <label className="block text-gray-700 dark:text-gray-300 mb-2">Password</label>
            <input
              type="password"
              id="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              placeholder="********"
              className="w-full px-4 py-2 rounded border focus:outline-none focus:ring-2 focus:ring-primary dark:bg-gray-700 dark:text-white"
            />
          </div>

          <div className="text-right mb-4">
            <a href="#" className="text-sm text-primary hover:underline dark:text-blue-400">
            
            </a>
          </div>

          <button onClick={LoginTest}
            type="submit"
            className="w-full bg-primary text-white py-2 rounded hover:bg-primary-dark transition"
          >
            Login
          </button>
          <NavLink to='/register'>
            <p className="text-sm text-center mt-4 text-gray-600 dark:text-gray-300 text-primary">
              Create Account
            </p>
          </NavLink>
        </form>
      </div>
    </section>
  );
};

export default Login;
