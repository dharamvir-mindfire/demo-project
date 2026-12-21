// __mocks__/react-redux.js
import React from "react";
const mockConnect = (mapStateToProps, mapDispatchToProps) => (Component) => {
  const MockedComponent = (props) => <Component {...props} />;
  const mapStateToPropsResult = mapStateToProps ? mapStateToProps({}) : {};
  const mapDispatchToPropsResult = mapDispatchToProps
    ? mapDispatchToProps(jest.fn())
    : {};
  return (props) => (
    <MockedComponent
      {...mapStateToPropsResult}
      {...mapDispatchToPropsResult}
      {...props}
    />
  );
};

export const connect = jest.fn().mockImplementation(mockConnect);
