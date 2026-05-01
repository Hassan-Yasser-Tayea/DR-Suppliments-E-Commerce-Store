import React from 'react';

const blogPosts = [
  {
    id: 1,
    image: 'https://www.verywellhealth.com/thmb/ghAxiC2dvDH18nyjkNFsT3zwmLU=/1500x0/filters:no_upscale():max_bytes(150000):strip_icc()/GettyImages-1290451277-b2c1cba8516745deaf6d0abd0d91e170.jpg',
    date: 'Jan 20, 2024',
    author: 'Dilshad',
    title: 'How to choose the right supplement for your health goals',
    description:
      'To choose the right supplement, first identify your specific health goal—like muscle gain, weight loss, or immunity boost. Then consult a healthcare professional to ensure it suits your body’s needs and is safe to use.',
    delay: 0,
  },
  {
    id: 2,
    image: 'https://steelsupplements.com/cdn/shop/articles/shutterstock_516665770_1000x.jpg?v=1642154757',
    date: 'Jan 20, 2024',
    author: 'Satya',
    title: 'What is the best time to take protein supplements?',
    description:
      'It is recommended to take them after exercise to enhance muscle recovery.',
    delay: 200,
  },
  {
    id: 3,
    image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRAzdY25RMzdkhliqS3BUA7eDf7X32kV77MUQ&s',
    date: 'Jan 20, 2024',
    author: 'Sabir',
    title: 'Can supplements replace meals or food?',
    description:
      'Supplements should not replace meals or food. They are meant to complement a balanced diet, not substitute it.',
    delay: 400,
  },
];

const Blog = () => {
  return (
    <div className="my-12">
      <div className="container">
        <div className="text-center mb-10 max-w-[600px] mx-auto space-y-2">
          <h1 className="text-3xl font-bold lg:text-4xl">Recent News</h1>
          <p className="text-xs text-gray-400">Explore Our Blogs</p>
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6 gap-y-8 sm:gap-4 md:gap-7">
          {blogPosts.map((post) => (
            <div
              key={post.id}
              data-aos="fade-up"
              data-aos-delay={post.delay}
              className="bg-white dark:bg-gray-900 aos-init aos-animate"
            >
              <div className="overflow-hidden rounded-2xl mb-2">
                <img
                  src={post.image}
                  alt={post.title}
                  className="w-full h-[220px] object-cover rounded-2xl hover:scale-105 duration-500"
                />
              </div>
              <div className="space-y-2">
                <p className="text-xs text-gray-500">
                  {post.date} by {post.author}
                </p>
                <p className="font-bold line-clamp-1">{post.title}</p>
                <p className="line-clamp-2 text-sm text-gray-600 dark:text-gray-400">
                  {post.description}
                </p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

export default Blog;
