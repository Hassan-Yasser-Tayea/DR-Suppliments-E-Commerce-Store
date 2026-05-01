import React from "react";

const ContactPage = () => {
  return (
    <section className="bg-white dark:bg-gray-900 py-16">
      <div className="container mx-auto px-4">
        <h2 className="text-3xl md:text-4xl font-bold text-center text-gray-800 dark:text-white mb-10">
          Contact Us
        </h2>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-10">
          <form className="bg-gray-50 dark:bg-gray-800 p-8 rounded-lg shadow">
            <div className="mb-4">
              <label className="block text-gray-700 dark:text-gray-300 mb-2">Full Name</label>
              <input
                type="text"
                placeholder="Enter your name"
                className="w-full px-4 py-2 rounded border focus:outline-none focus:ring-2 focus:ring-primary dark:bg-gray-700 dark:text-white"
              />
            </div>

            <div className="mb-4">
              <label className="block text-gray-700 dark:text-gray-300 mb-2">Email</label>
              <input
                type="email"
                placeholder="you@example.com"
                className="w-full px-4 py-2 rounded border focus:outline-none focus:ring-2 focus:ring-primary dark:bg-gray-700 dark:text-white"
              />
            </div>

            <div className="mb-4">
              <label className="block text-gray-700 dark:text-gray-300 mb-2">Subject</label>
              <input
                type="text"
                placeholder="Subject"
                className="w-full px-4 py-2 rounded border focus:outline-none focus:ring-2 focus:ring-primary dark:bg-gray-700 dark:text-white"
              />
            </div>

            <div className="mb-4">
              <label className="block text-gray-700 dark:text-gray-300 mb-2">Message</label>
              <textarea
                rows="5"
                placeholder="Write your message here..."
                className="w-full px-4 py-2 rounded border focus:outline-none focus:ring-2 focus:ring-primary dark:bg-gray-700 dark:text-white"
              ></textarea>
            </div>

            <button
              type="submit"
              className="bg-primary text-white px-6 py-2 rounded hover:bg-primary-dark transition"
            >
              Send Message
            </button>
          </form>

          <div className="flex flex-col justify-center bg-gray-100 dark:bg-gray-800 p-8 rounded-lg shadow">
            <h3 className="text-xl font-semibold text-gray-800 dark:text-white mb-4">Contact Information</h3>
            <p className="text-gray-600 dark:text-gray-300 mb-2">
              📍 Address: Cairo, Egypt
            </p>
            <p className="text-gray-600 dark:text-gray-300 mb-2">
              📞 Phone: +20 123 456 789
            </p>
            <p className="text-gray-600 dark:text-gray-300 mb-2">
              📧 Email: contact@example.com
            </p>
            <p className="text-gray-600 dark:text-gray-300 mt-4">
              Available Sunday to Thursday, 9 AM to 5 PM.
            </p>
          </div>
        </div>
      </div>
    </section>
  );
};

export default ContactPage;
