import React, { useEffect, useState } from 'react';

const OrderList = () => {
  const [orders, setOrders] = useState([]);
  const [error, setError] = useState('');

  useEffect(() => {
    fetch("https://localhost:7087/api/Order")
      .then((response) => {
        return response.json();
      })
      .then((Result) => setOrders(Result.data))
      .catch((err) => setError(err.message));
  }, []);

  return (
    <div className="min-h-screen bg-gradient-to-br from-gray-100 to-blue-100 dark:from-gray-900 dark:to-gray-800 p-6">
      <div className="max-w-7xl mx-auto">
        <h1 className="text-3xl font-extrabold text-center text-gray-800 dark:text-white mb-8">
          📦 Orders List
        </h1>

        {error && (
          <div className="bg-red-100 text-red-700 p-4 mb-4 rounded-md text-center shadow">
            {error}
          </div>
        )}

        <div className="overflow-x-auto shadow-2xl rounded-2xl border border-gray-200 dark:border-gray-700">
          <table className="min-w-full bg-white dark:bg-gray-900 text-sm text-gray-800 dark:text-gray-200">
            <thead>
              <tr className="bg-blue-100 dark:bg-gray-700 text-left text-gray-700 dark:text-gray-100 uppercase text-xs font-bold">
                <th className="py-3 px-6 border-b border-gray-300">Order ID</th>
                <th className="py-3 px-6 border-b border-gray-300">User ID</th>
                <th className="py-3 px-6 border-b border-gray-300">Order Date</th>
                <th className="py-3 px-6 border-b border-gray-300">Total Amount</th>
              </tr>
            </thead>
            <tbody>
              {orders.map((order, index) => (
                <tr key={order.orderID} className={`hover:bg-blue-50 dark:hover:bg-gray-800 transition duration-150 ${index % 2 === 0 ? 'bg-white dark:bg-gray-900' : 'bg-gray-50 dark:bg-gray-800'}`}>
                  <td className="py-3 px-6 border-b border-gray-200">{order.orderID}</td>
                  <td className="py-3 px-6 border-b border-gray-200">{order.userID}</td>
                  <td className="py-3 px-6 border-b border-gray-200">{new Date(order.orderDate).toLocaleString()}</td>
                  <td className="py-3 px-6 border-b border-gray-200 text-green-600 dark:text-green-400 font-semibold">${order.totalAmount.toFixed(2)}</td>
                </tr>
              ))}
              {orders.length === 0 && !error && (
                <tr>
                  <td colSpan="5" className="text-center py-6 text-gray-400 dark:text-gray-500">
                    No orders found.
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default OrderList;
