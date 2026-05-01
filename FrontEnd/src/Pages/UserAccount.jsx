import React, { useState, useEffect } from "react";

const UserAccount = () => {
  const [user, setUser] = useState({
    name: '',
    email: ''
  });

  useEffect(() => {
    const storedName = localStorage.getItem("UserName") || '';
    const storedEmail = localStorage.getItem("Email") || '';
    setUser({ name: storedName, email: storedEmail });
  }, []);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setUser(prev => ({ ...prev, [name]: value }));
  };

  return (
    <div className="max-w-3xl mx-auto p-6 bg-white shadow-md rounded-lg mt-8">
      <h1 className="text-2xl font-bold text-gray-800 mb-6 text-center">User Account</h1>

      <div className="space-y-4">
        <div>
          <label className="block text-sm font-medium text-gray-700">Name</label>
          <input
            type="text"
            name="name"
            value={user.name}
            disabled
            className="mt-1 w-full p-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700">Email</label>
          <input
            type="email"
            name="email"
            value={user.email}
            disabled
            className="mt-1 w-full p-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
          />
        </div>
      </div>
    </div>
  );
};

export default UserAccount;
