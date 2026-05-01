import React from 'react';

const Banner2 = () => {
  return (
    <div className="min-h-[550px] flex justify-center items-center py-12">
      <div className="container">
        <div
          className="grid grid-cols-1 md:grid-cols-3 gap-6 items-center text-white rounded-3xl"
          style={{ backgroundColor: 'rgb(45, 204, 111)' }}
        >
          <div className="p-6 sm:p-8">
            <p data-aos="slide-right" className="text-sm">
              Save 30%
            </p>
            <h1 data-aos="zoom-out" className="uppercase text-4xl lg:text-7xl font-bold">
              Energy Boost
            </h1>
            <p data-aos="fade-up" className="text-sm">
              Jan 14 - Jan 28
            </p>
          </div>

          <div data-aos="zoom-in" className="h-full flex items-center">
           
          </div>

          <div className="flex flex-col justify-center gap-4 p-6 sm:p-8">
            <p data-aos="zoom-out" className="font-bold text-xl">
              Vitamin Power
            </p>
            <p data-aos="fade-up" className="text-3xl sm:text-5xl font-bold">
              Healthy Deals
            </p>
            <p data-aos="fade-up" className="text-sm tracking-wide leading-5">
              Get your daily dose of wellness with our top supplements for strength and immunity.
            </p>
            <div data-aos="fade-up" data-aos-offset="0">
              <button
                className="bg-white py-2 px-4 rounded-full"
                style={{ color: 'rgb(45, 204, 111)' }}
              >
                Shop Now
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Banner2;
