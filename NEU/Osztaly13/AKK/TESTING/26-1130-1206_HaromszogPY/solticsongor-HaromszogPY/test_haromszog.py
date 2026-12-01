import unittest

from haromszog import Haromszog


class HaromszogTest(unittest.TestCase):
    def test_megszerkesztheto(self):
        self.assertTrue(Haromszog.megszerkesztheto(3, 4, 5))
        self.assertTrue(Haromszog.megszerkesztheto(2, 2, 2))
        self.assertTrue(Haromszog.megszerkesztheto(2.5, 3.5, 4.5))

    def test_c_tul_hosszu(self):
        self.assertFalse(Haromszog.megszerkesztheto(1, 2, 3))
        self.assertFalse(Haromszog.megszerkesztheto(1, 2, 4))

    def test_b_tul_hosszu(self):
        self.assertFalse(Haromszog.megszerkesztheto(1, 3, 2))
        self.assertFalse(Haromszog.megszerkesztheto(1, 4, 2))

    def test_a_tul_hosszu(self):
        self.assertFalse(Haromszog.megszerkesztheto(3, 1, 2))
        self.assertFalse(Haromszog.megszerkesztheto(4, 1, 2))

    def test_nulla_vagy_negativ_oldal(self):
        self.assertFalse(Haromszog.megszerkesztheto(0, 0, 0))
        self.assertFalse(Haromszog.megszerkesztheto(0, 2, 2))
        self.assertFalse(Haromszog.megszerkesztheto(-3, 4, 5))
        self.assertFalse(Haromszog.megszerkesztheto(-3, -4, -5))
