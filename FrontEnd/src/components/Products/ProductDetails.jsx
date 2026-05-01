import React, { useState, useEffect } from 'react';
import { useParams } from 'react-router-dom';

function ProductDetails() {
  const { id } = useParams();
  const [product, setProduct] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchProduct = async () => {
      try {
        const response = await fetch(`https://localhost:7087/api/Products/${id}`);
        const Result = await response.json();
        if(Result.success) {
        setProduct(Result.data);
        setLoading(false);
        }

      } catch (error) {
        setError(error);
        setLoading(false);
      }
    };

    fetchProduct();
  }, [id]);

  if (loading) return <div className="text-center mt-10 text-blue-600 dark:text-blue-400">Loading product details...</div>;
  if (error) return <div className="text-center mt-10 text-red-600 dark:text-red-400">Error: {error.message}</div>;
  if (!product) return <div className="text-center mt-10 text-gray-600 dark:text-gray-400">Product not found.</div>;

  const imageUrl = product.imageUrl || 'https://via.placeholder.com/400x300?text=No+Image';

  return (
    <div className="max-w-3xl mx-auto mt-12 px-6 py-8 bg-white dark:bg-gray-800 shadow-lg rounded-2xl border border-gray-100 dark:border-gray-700">
      <h1 className="text-3xl font-bold mb-6 text-blue-800 dark:text-blue-300 text-center">Product Details</h1>

      <div className="mb-6">
        <img
        src={product.imageURL}
          alt={product.productName}
          className="w-full h-72 object-cover rounded-lg border border-gray-200 dark:border-gray-600 shadow-sm"
        />
      </div>

      <div className="space-y-4 text-gray-700 dark:text-gray-300 text-lg">
        <div className="flex justify-between">
          <span className="font-semibold">Product Name:</span>
          <span>{product.productName}</span>
        </div>

        <div className="flex justify-between">
          <span className="font-semibold">Price:</span>
          <span className="text-green-600 dark:text-green-400 font-bold">${product.price}</span>
        </div>

        <div className="flex flex-col">
          <span className="font-semibold mb-1">Description:</span>
          <p className="text-gray-600 dark:text-gray-400">{product.description || 'No description available.'}</p>
        </div>
      </div>

      <div className="mt-8 text-center">
        <button className="bg-blue-600 hover:bg-blue-700 dark:bg-blue-500 dark:hover:bg-blue-600 text-white font-semibold py-2 px-6 rounded-lg transition duration-300">
          Add to Cart
        </button>
      </div>
    </div>
  );
}
export default ProductDetails;
