import React from "react"
import aboutDoctorSuplliments from  '/about-doctor-suplliments.png'
const About = () => {
  return (
    <div className="bg-white dark:bg-gray-900 dark:text-white py-12 px-6 md:px-20">
      <div className="max-w-6xl mx-auto">
        <h1 className="text-4xl md:text-5xl font-bold mb-4 text-center text-primary">
          About Doctory Supplements
        </h1>
        <p className="text-lg text-gray-600 dark:text-gray-300 text-center mb-10 max-w-3xl mx-auto">
          Welcome to <strong>Doctory Supplements</strong>, your trusted partner in health and wellness.
          Our mission is to empower you with high-quality, scientifically formulated dietary supplements
          that help you live a healthier and more active life.
        </p>

        <img
          src={aboutDoctorSuplliments}
          alt="About Us Banner"
          className="rounded-lg mb-12 shadow-lg"
        />

        <div className="grid md:grid-cols-3 gap-8 text-left mb-16">
          <div>
            <h3 className="text-xl font-semibold text-primary mb-2">Our Mission</h3>
            <p className="text-gray-600 dark:text-gray-400">
              To provide premium dietary supplements that support a wide range of health needs — from boosting immunity
              to improving digestion, sleep, and mental clarity — all backed by science and made with care.
            </p>
          </div>
          <div>
            <h3 className="text-xl font-semibold text-primary mb-2">Our Vision</h3>
            <p className="text-gray-600 dark:text-gray-400">
              To become the leading e-commerce platform for health and nutrition in the Middle East and beyond,
              offering accessible, reliable, and innovative solutions that improve lives.
            </p>
          </div>
          <div>
            <h3 className="text-xl font-semibold text-primary mb-2">Our Core Values</h3>
            <ul className="list-disc list-inside text-gray-600 dark:text-gray-400">
              <li>Integrity & Transparency</li>
              <li>Scientific Accuracy</li>
              <li>Customer-Centric Approach</li>
              <li>Innovation & Growth</li>
              <li>Sustainability & Health Awareness</li>
            </ul>
          </div>
        </div>

        <div className="mb-16">
          <h2 className="text-3xl font-bold text-primary mb-6 text-center">Why Choose Us?</h2>
          <div className="grid md:grid-cols-2 gap-10">
            <div>
              <h4 className="text-lg font-semibold mb-2">✔️ Trusted Formulations</h4>
              <p className="text-gray-600 dark:text-gray-400">
                All our products are formulated by experts in nutrition and healthcare, and tested for safety and efficacy.
              </p>
            </div>
            <div>
              <h4 className="text-lg font-semibold mb-2">✔️ Quality Ingredients</h4>
              <p className="text-gray-600 dark:text-gray-400">
                We use only the highest quality natural ingredients, free from harmful additives or fillers.
              </p>
            </div>
            <div>
              <h4 className="text-lg font-semibold mb-2">✔️ Fast & Secure Delivery</h4>
              <p className="text-gray-600 dark:text-gray-400">
                Our delivery system ensures your supplements arrive quickly and safely, with support for COD and secure online payment.
              </p>
            </div>
            <div>
              <h4 className="text-lg font-semibold mb-2">✔️ Customer Support</h4>
              <p className="text-gray-600 dark:text-gray-400">
                We offer exceptional customer service, answering your questions and guiding you to the right choices for your health.
              </p>
            </div>
          </div>
        </div>

        <div className="text-center border-t border-gray-300 dark:border-gray-700 pt-6">
          <p className="text-sm text-gray-500 dark:text-gray-400">
            © {new Date().getFullYear()} Doctory Supplements. All rights reserved.
          </p>
        </div>
      </div>
    </div>
  );
};

export default About;
