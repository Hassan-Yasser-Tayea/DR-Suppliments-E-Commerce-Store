import React, { useEffect } from 'react';
import AOS from 'aos';
import 'aos/dist/aos.css';

const Banner = () => {
  useEffect(() => {
    AOS.init({ duration: 1000 });
  }, []);

  return (
    <div className="container mx-auto">
      <div
        className="grid grid-cols-1 md:grid-cols-3 gap-6 items-center text-white rounded-3xl"
        style={{ backgroundColor: 'rgb(244, 44, 55)' }}
      >
        <div className="p-6 sm:p-8">
          <p data-aos="slide-right" className="text-sm">
            Up to 30% OFF
          </p>
          <h1 data-aos="zoom-out" className="uppercase text-4xl lg:text-7xl font-bold">
            Doctor Supplement
          </h1>
          <p data-aos="fade-up" className="text-sm">
            Winter Deals | Jan 10 - Jan 28
          </p>
        </div>

        <div data-aos="zoom-in" className="h-full flex items-center">
         
        </div>

        <div className="flex flex-col justify-center gap-4 p-6 sm:p-8">
          <p data-aos="zoom-out" className="font-bold text-xl">
            Premium Supplements
          </p>
          <p data-aos="fade-up" className="text-3xl sm:text-5xl font-bold">
            Winter Sale
          </p>
          <p data-aos="fade-up" className="text-sm tracking-wide leading-5">
            Boost your health with our top-quality vitamins, proteins, and more at unbeatable prices.
          </p>
          <div data-aos="fade-up" data-aos-offset="0">
            <button className="bg-white py-2 px-4 rounded-full" style={{ color: 'rgb(244, 44, 55)' }}>
              Shop Now
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Banner;
