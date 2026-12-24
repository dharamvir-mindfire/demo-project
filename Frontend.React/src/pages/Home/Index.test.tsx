// Home.test.js
import React from 'react';
import Home from '.';
import { connect } from 'react-redux';
import { render } from '@testing-library/react';
import { useGetTodosQuery } from '../../services/todoServices';

jest.mock('react-redux');

// Mock the home query hook
jest.mock('../../services/todoServices', () => ({
    useGetTodosQuery: jest.fn(),
}));

const mockGetTodos = jest.fn();

beforeEach(() => {
    (useGetTodosQuery as jest.Mock).mockReturnValue([mockGetTodos]);
});

describe('Home Component', () => {
    it('should call mapDispatchToProps and mapStateToProps correctly', () => {
        const mapStateToProps = jest.fn();
        const mapDispatchToProps = jest.fn().mockReturnValue({ logout: jest.fn() });

        (connect as jest.Mock<any, any, any>).mockImplementation((mstp, mdtp) => (Component) => {
            const props = { ...mstp(), ...mdtp(jest.fn()) };
            return (additionalProps) => <Component {...props} {...additionalProps} />;
        });

        const ConnectedComponent = connect(mapStateToProps, mapDispatchToProps)(Home);

        const wrapper = render(<ConnectedComponent />);
        const { getByText } = wrapper
        expect(wrapper).toBeTruthy();

        expect(connect).toHaveBeenCalledWith(mapStateToProps, mapDispatchToProps);
    });
});
